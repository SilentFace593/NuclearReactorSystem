using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using static Game.UI.Menu.AssetUploadPanelUISystem;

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
            m_Setting.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(m_Setting));
            GameManager.instance.localizationManager.AddSource("fr-FR", new LocaleFR(m_Setting));

            AssetDatabase.global.LoadSettings(nameof(NuclearReactorSystem), m_Setting, new Setting(this));

            // Simulation : dégradation / rénovation, tourne en continu pendant la partie
            updateSystem.UpdateAt<NuclearReactorSimulationSystem>(SystemUpdatePhase.GameSimulation);
            updateSystem.UpdateAt<NuclearReactorUISystem>(SystemUpdatePhase.UIUpdate);

            // Sauvegarde : le buffer ReactorState est sérialisé automatiquement avec l'entité,
            // mais le système doit être enregistré pour être présent au (dé)chargement
            updateSystem.UpdateAt<NuclearReactorSimulationSystem>(SystemUpdatePhase.Serialize);
            updateSystem.UpdateAt<NuclearReactorSimulationSystem>(SystemUpdatePhase.Deserialize);

            // Init du buffer sur les centrales nucléaires (nouvelle partie ou mod ajouté à une save existante)

        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
            Instance = null;
            if (m_Setting != null)
            {
                m_Setting.UnregisterInOptionsUI();
                m_Setting = null;
            }
        }
    }
}