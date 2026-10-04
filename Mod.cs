using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;

namespace NuclearReactorSystem
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(NuclearReactorSystem)}.{nameof(Mod)}").SetShowsErrorsInUI(false);

        public static Mod Instance { get; private set; }
        public Setting Settings => m_Setting;
        private Setting m_Setting;

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));
            Instance = this;

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            m_Setting = new Setting(this);

            // Charger AVANT d'enregistrer dans l'UI des options
            AssetDatabase.global.LoadSettings(nameof(NuclearReactorSystem), m_Setting, new Setting(this));

            log.Info($"[SETTINGS] Chargé : Wear={m_Setting.WearRatePerMinute}, Cost={m_Setting.RebuildCost}, Renov={m_Setting.RenovationTimeSeconds}");

            m_Setting.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(m_Setting));
            GameManager.instance.localizationManager.AddSource("fr-FR", new LocaleFR(m_Setting));

            updateSystem.UpdateAt<NuclearReactorSimulationSystem>(SystemUpdatePhase.GameSimulation);
            updateSystem.UpdateAt<NuclearReactorUISystem>(SystemUpdatePhase.UIUpdate);

            updateSystem.UpdateAt<NuclearReactorSimulationSystem>(SystemUpdatePhase.Serialize);
            updateSystem.UpdateAt<NuclearReactorSimulationSystem>(SystemUpdatePhase.Deserialize);
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
            Instance = null;
            if (m_Setting != null)
            {
                // Force l'écriture sur disque avant de quitter
                m_Setting.ApplyAndSave();
                m_Setting.UnregisterInOptionsUI();
                m_Setting = null;
            }
        }
    }
}