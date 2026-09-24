using Colossal;
using System.Collections.Generic;

namespace NuclearReactorSystem
{
    public class LocaleFR : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleFR(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "Nuclear Reactor System" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kMainGroup), "Principal" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.RenovationTimeSeconds)), "Temps de rénovation (secondes)" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.RenovationTimeSeconds)), "Temps en secondes réelles pour qu'un réacteur se rénove entièrement de 0% à 100% d'efficacité." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.RebuildCost)), "Coût de reconstruction" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.RebuildCost)), "Coût en crédits pour reconstruire un réacteur détruit." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.WearRatePerMinute)), "Taux d'usure (% par minute)" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.WearRatePerMinute)), "Perte d'efficacité par minute réelle pendant qu'un réacteur fonctionne." },

                // Panel
                { LocaleKeys.Panel_Title, "Réacteur nucléaire" },
                { LocaleKeys.Panel_ReactorLabel, "Réacteur" },
                { LocaleKeys.Panel_StatusRunning, "En service" },
                { LocaleKeys.Panel_StatusRenovating, "En rénovation" },
                { LocaleKeys.Panel_StatusDestroyed, "Hors service" },
                { LocaleKeys.Panel_StatusUnknown, "?" },
                { LocaleKeys.Panel_RenovateButton, "Rénover" },
                { LocaleKeys.Panel_RebuildButton, "Reconstruire" },
                { LocaleKeys.Panel_RebuildBlocked, "Reconstruction impossible (fonds insuffisants)" },
                { LocaleKeys.Panel_RebuildCostPrefix, "Coût : " },
                { LocaleKeys.Panel_CreditsWord, "crédits" },

                // Alert
                { LocaleKeys.Alert_IconTooltip, "Un réacteur nucléaire est critique (≤10% d'efficacité)" },
                { LocaleKeys.Alert_IconAlt, "Alerte réacteur nucléaire" },
            };
        }

        public void Unload() { }
    }
}