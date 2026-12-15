namespace PersonalPresentationWebsite.Configuration
{
    public sealed class DataStoreSettings
    {
        public static string SectionName => "dataStore";

        public string PortfolioPath { get; set; } = string.Empty;

        public string SkillsPath { get; set; } = string.Empty;

        public string TimelinePath { get; set; } = string.Empty;
    }
}
