namespace PersonalPresentationWebsite.IntegrationTests.Infrastructure
{
    internal static class TestGitHubIdentity
    {
        internal static string Username => "DummyUser";

        internal static string Repository => "octokit";

        internal static string RepositoryEndpoint => $"/api/github/repos/{Username}/{Repository}";

        internal static string RepositoryResource => $"repos/{Username}/{Repository}";

        internal static string LatestReleaseEndpoint => $"/api/github/repos/{Username}/{Repository}/releases/latest";

        internal static string LatestReleaseResource => $"repos/{Username}/{Repository}/releases/latest";

        internal static string ProfileResource => $"users/{Username}";

        internal static string RepositoriesResource(int page)
            => $"users/{Username}/repos?per_page=100&page={page}";
    }
}
