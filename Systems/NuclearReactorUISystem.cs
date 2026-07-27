using Colossal.UI.Binding;
using Game.City; // pour PlayerMoney
using Game.Tools;
using Game.UI;
using Unity.Entities;
using Unity.Collections;

namespace NuclearReactorSystem
{
    public partial class NuclearReactorUISystem : UISystemBase
    {
        private const string kGroup = "nuclearReactor";

        private ToolSystem m_ToolSystem;
        private EntityManager m_EntityManager;
        private RawValueBinding m_ReactorsBinding;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_EntityManager = World.EntityManager;

            AddUpdateBinding(new GetterValueBinding<bool>(kGroup, "panelVisible", HasSelectedNuclearPlant));
            AddUpdateBinding(m_ReactorsBinding = new RawValueBinding(kGroup, "reactorsData", WriteReactors));
            AddBinding(new TriggerBinding<int>(kGroup, "renovate", Renovate));
            AddBinding(new TriggerBinding<int>(kGroup, "rebuild", Rebuild));

            // Alerte simple : icône visible si au moins un réacteur critique
            AddUpdateBinding(new GetterValueBinding<bool>(kGroup, "alertActive", HasCriticalReactor));
        }

        private bool HasSelectedNuclearPlant()
        {
            Entity selected = m_ToolSystem.selected;
            return selected != Entity.Null
                && m_EntityManager.Exists(selected)
                && m_EntityManager.HasComponent<ReactorState>(selected);
        }

        private void WriteReactors(IJsonWriter writer)
        {
            Entity selected = m_ToolSystem.selected;
            Mod.log.Info($"[ALERT-DIAG] WriteReactors selected={selected}");

            if (selected == Entity.Null || !m_EntityManager.Exists(selected)
                || !m_EntityManager.HasBuffer<ReactorState>(selected))
            {
                writer.ArrayBegin(0u);
                writer.ArrayEnd();
                return;
            }

            var buffer = m_EntityManager.GetBuffer<ReactorState>(selected);
            int rebuildCost = Mod.Instance.Settings.RebuildCost;

            int currentMoney = 0;
            if (SystemAPI.HasSingleton<PlayerMoney>())
                currentMoney = SystemAPI.GetSingleton<PlayerMoney>().money;

            bool canAfford = currentMoney >= rebuildCost;

            writer.ArrayBegin((uint)buffer.Length);
            for (int i = 0; i < buffer.Length; i++)
            {
                var r = buffer[i];
                writer.TypeBegin("nuclearReactor.ReactorInfo");
                writer.PropertyName("index");
                writer.Write(r.reactorIndex);
                writer.PropertyName("efficiency");
                writer.Write(r.efficiency);
                writer.PropertyName("status");
                writer.Write((int)r.status);
                writer.PropertyName("rebuildCost");
                writer.Write(rebuildCost);
                writer.PropertyName("canAffordRebuild");
                writer.Write(canAfford);
                writer.TypeEnd();
            }
            writer.ArrayEnd();
        }

        private bool HasCriticalReactor()
        {
            if (World == null || !World.IsCreated) return false;

            var query = m_EntityManager.CreateEntityQuery(ComponentType.ReadOnly<ReactorState>());
            var entities = query.ToEntityArray(Allocator.Temp);

            bool found = false;
            foreach (var entity in entities)
            {
                if (!m_EntityManager.HasBuffer<ReactorState>(entity)) continue;
                var buffer = m_EntityManager.GetBuffer<ReactorState>(entity);
                for (int i = 0; i < buffer.Length; i++)
                {
                    var r = buffer[i];
                    if (r.status == ReactorStatus.Running && r.efficiency <= 10f)
                    {
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }

            entities.Dispose();
            return found;
        }

        private void Renovate(int reactorIndex)
        {
            Entity selected = m_ToolSystem.selected;
            if (selected == Entity.Null || !m_EntityManager.HasBuffer<ReactorState>(selected)) return;

            var buffer = m_EntityManager.GetBuffer<ReactorState>(selected);
            if (reactorIndex < 0 || reactorIndex >= buffer.Length) return;

            var r = buffer[reactorIndex];
            if (r.status == ReactorStatus.Running)
            {
                r.status = ReactorStatus.Renovating;
                buffer[reactorIndex] = r;
            }
        }

        private bool TryDeductMoney(int amount)
        {
            if (!SystemAPI.HasSingleton<PlayerMoney>()) return false;

            var playerMoney = SystemAPI.GetSingletonRW<PlayerMoney>();
            if (playerMoney.ValueRO.money < amount) return false;

            playerMoney.ValueRW.Subtract(amount);
            return true;
        }

        private void Rebuild(int reactorIndex)
        {
            Entity selected = m_ToolSystem.selected;
            if (selected == Entity.Null || !m_EntityManager.HasBuffer<ReactorState>(selected)) return;

            var buffer = m_EntityManager.GetBuffer<ReactorState>(selected);
            if (reactorIndex < 0 || reactorIndex >= buffer.Length) return;

            var r = buffer[reactorIndex];
            if (r.status != ReactorStatus.Destroyed) return;

            int cost = Mod.Instance.Settings.RebuildCost;
            if (!TryDeductMoney(cost)) return; // fonds insuffisants, on ne fait rien

            r.status = ReactorStatus.Running;
            r.efficiency = 100f;
            buffer[reactorIndex] = r;
        }
    }
}