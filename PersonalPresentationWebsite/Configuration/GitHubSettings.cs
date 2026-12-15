namespace PersonalPresentationWebsite.Configuration
{
    public sealed class GitHubSettings
    {
        public static string SectionName => "gitHub";

        public string RegistrationDate { get; set; } = string.Empty;
    }
}
