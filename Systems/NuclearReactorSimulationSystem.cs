using Game;
using Game.Buildings;
using Game.Prefabs;
using Game.Simulation; // pour ElectricityBuildingConnection, ElectricityFlowEdge
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace NuclearReactorSystem
{
    public partial class NuclearReactorSimulationSystem : GameSystemBase
    {
        private PrefabSystem m_PrefabSystem;


        protected override void OnCreate()
        {
            base.OnCreate();
            m_PrefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();

            Mod.log.Info($"[ALERT-DIAG] NuclearReactorSimulationSystem World.Name = {World.Name}");
        }

        protected override void OnUpdate()
        {
            InitializeMissingReactors();

            float dt = UnityEngine.Time.deltaTime;
            var setting = Mod.Instance.Settings;

            var query = GetEntityQuery(
                ComponentType.ReadWrite<ElectricityProducer>(),
                ComponentType.ReadWrite<ReactorState>(),
                ComponentType.ReadOnly<NuclearPlantData>(),
                ComponentType.ReadOnly<Building>(),
                ComponentType.ReadOnly<ElectricityBuildingConnection>());

            var entities = query.ToEntityArray(Allocator.Temp);

            foreach (var entity in entities)
            {
                var producer = EntityManager.GetComponentData<ElectricityProducer>(entity);
                var plantData = EntityManager.GetComponentData<NuclearPlantData>(entity);
                var building = EntityManager.GetComponentData<Building>(entity);
                var buildingConnection = EntityManager.GetComponentData<ElectricityBuildingConnection>(entity);
                var reactors = EntityManager.GetBuffer<ReactorState>(entity);

                // Usure/rénovation des réacteurs : continue de tourner en interne, indépendamment de la désactivation
                float halfCapacity = plantData.baseCapacity / 2f;
                int totalCapacity = 0;

                for (int i = 0; i < reactors.Length; i++)
                {
                    var r = reactors[i];
                    switch (r.status)
                    {
                        case ReactorStatus.Running:
                            r.efficiency = math.max(0f, r.efficiency - (setting.WearRatePerMinute / 60f) * dt);
                            if (r.efficiency <= 0f) r.status = ReactorStatus.Destroyed;
                            totalCapacity += (int)(halfCapacity * (r.efficiency / 100f));
                            break;

                        case ReactorStatus.Renovating:
                            float rate = 100f / setting.RenovationTimeSeconds;
                            r.efficiency = math.min(100f, r.efficiency + rate * dt);
                            if (r.efficiency >= 100f) r.status = ReactorStatus.Running;
                            break;

                        case ReactorStatus.Destroyed:
                            break;
                    }
                    reactors[i] = r;
                }

                // Si le joueur a désactivé manuellement le bâtiment, on ne touche à AUCUNE donnée de production/flux :
                // on laisse le jeu vanilla gérer entièrement l'affichage et le réseau électrique
                bool isManuallyDeactivated = (building.m_OptionMask & (1u << (int)BuildingOption.Inactive)) != 0;
                if (isManuallyDeactivated) continue;

                producer.m_Capacity = totalCapacity;
                EntityManager.SetComponentData(entity, producer);

                if (buildingConnection.m_ProducerEdge != Entity.Null &&
                    EntityManager.HasComponent<ElectricityFlowEdge>(buildingConnection.m_ProducerEdge))
                {
                    var flowEdge = EntityManager.GetComponentData<ElectricityFlowEdge>(buildingConnection.m_ProducerEdge);
                    flowEdge.m_Capacity = totalCapacity;
                    EntityManager.SetComponentData(buildingConnection.m_ProducerEdge, flowEdge);
                }
            }

            entities.Dispose();
        }
        private void InitializeMissingReactors()
        {
            var query = GetEntityQuery(new EntityQueryDesc
            {
                All = new[]
                {
            ComponentType.ReadOnly<ElectricityProducer>(),
            ComponentType.ReadOnly<PrefabRef>()
        },
                None = new[] { ComponentType.ReadOnly<ReactorState>() }
            });

            var entities = query.ToEntityArray(Allocator.Temp);
            foreach (var entity in entities)
            {
                var prefabRef = EntityManager.GetComponentData<PrefabRef>(entity);
                if (!IsNuclearPlant(prefabRef)) continue;

                var producer = EntityManager.GetComponentData<ElectricityProducer>(entity);

                // Ignore les entités transitoires (en construction, pas encore fonctionnelles)
                if (producer.m_Capacity <= 0) continue;

                EntityManager.AddComponentData(entity, new NuclearPlantData { baseCapacity = producer.m_Capacity });

                var buffer = EntityManager.AddBuffer<ReactorState>(entity);
                buffer.Add(new ReactorState { reactorIndex = 0, efficiency = 100f, status = ReactorStatus.Running, renovationTimer = 0f });
                buffer.Add(new ReactorState { reactorIndex = 1, efficiency = 100f, status = ReactorStatus.Running, renovationTimer = 0f });

                Mod.log.Info($"ReactorState initialisé pour '{entity.Index}' — baseCapacity={producer.m_Capacity}");
            }
            entities.Dispose();
        }


        private bool IsNuclearPlant(PrefabRef prefabRef)
        {
            var prefab = m_PrefabSystem.GetPrefab<PrefabBase>(prefabRef);
            return prefab != null && prefab.name.Contains("NuclearPowerPlant");
        }
    }
}