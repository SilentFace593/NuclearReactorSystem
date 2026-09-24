using Colossal;
using System.Collections.Generic;

namespace NuclearReactorSystem
{
    public class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleEN(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "Nuclear Reactor System" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kMainGroup), "Main" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.RenovationTimeSeconds)), "Renovation time (seconds)" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.RenovationTimeSeconds)), "Time in real seconds for a reactor to fully renovate from 0% to 100% efficiency." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.RebuildCost)), "Rebuild cost" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.RebuildCost)), "Cost in credits to rebuild a destroyed reactor." },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.WearRatePerMinute)), "Wear rate (% per minute)" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.WearRatePerMinute)), "Efficiency loss per real-time minute while a reactor is running." },

                // Panel
                { LocaleKeys.Panel_Title, "Nuclear Reactor" },
                { LocaleKeys.Panel_ReactorLabel, "Reactor" },
                { LocaleKeys.Panel_StatusRunning, "In service" },
                { LocaleKeys.Panel_StatusRenovating, "Under renovation" },
                { LocaleKeys.Panel_StatusDestroyed, "Out of service" },
                { LocaleKeys.Panel_StatusUnknown, "?" },
                { LocaleKeys.Panel_RenovateButton, "Renovate" },
                { LocaleKeys.Panel_RebuildButton, "Rebuild" },
                { LocaleKeys.Panel_RebuildBlocked, "Reconstruction impossible (insufficient funds)" },
                { LocaleKeys.Panel_RebuildCostPrefix, "Cost : " },
                { LocaleKeys.Panel_CreditsWord, "credits" },

                // Alert
                { LocaleKeys.Alert_IconTooltip, "A nuclear reactor is critical (≤10% efficiency)" },
                { LocaleKeys.Alert_IconAlt, "Nuclear reactor alert" },
            };
        }

        public void Unload() { }
    }
}