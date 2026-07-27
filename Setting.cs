using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;

namespace NuclearReactorSystem
{
    [FileLocation(nameof(NuclearReactorSystem))]
    [SettingsUIGroupOrder(kMainGroup)]
    [SettingsUIShowGroupName(kMainGroup)]
    public class Setting : ModSetting
    {
        public const string kMainGroup = "Main";

        public Setting(IMod mod) : base(mod) { }

        [SettingsUISlider(min = 100, max = 1200, step = 100, unit = Unit.kInteger)]
        [SettingsUISection(kMainGroup)]
        public int RenovationTimeSeconds { get; set; } = 500; // 500s pour 100% = 1%/5s par défaut

        [SettingsUISlider(min = 500000, max = 5000000, step = 500000, unit = Unit.kInteger)]
        [SettingsUISection(kMainGroup)]
        public int RebuildCost { get; set; } = 2000000;

        [SettingsUISlider(min = 0.1f, max = 5f, step = 0.1f, unit = Unit.kFloatSingleFraction)]
        [SettingsUISection(kMainGroup)]
        public float WearRatePerMinute { get; set; } = 1f;

        public override void SetDefaults()
        {
            RenovationTimeSeconds = 500;
            RebuildCost = 2000000;
            WearRatePerMinute = 1f;
        }
    }
}