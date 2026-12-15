using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

using PersonalPresentationWebsite.Configuration;

namespace PersonalPresentationWebsite.Endpoints
{
    public static class GitHubEndpoints
    {
        public static string CachePolicyName => "GitHub";

        private static int RepositoryPageSize => 100;

        public static void MapGitHubEndpoints(
            this WebApplication application,
            ProfileSettings profileSettings,
            IEnumerable<string> repositories)
        {
            string gitHubUsername = profileSettings.GitHubUsername;

            MapResource(application, "profile", $"users/{gitHubUsername}");
            MapResource(
                application,
                "pull-requests",
                $"search/issues?q=author:{gitHubUsername}+type:pr&per_page=1");
            MapResource(
                application,
                "issues",
                $"search/issues?q=author:{gitHubUsername}+type:issue&per_page=1");
            MapResource(
                application,
                "commits",
                $"search/commits?q=author:{gitHubUsername}&per_page=1");
            application.MapGet(
                    "/api/github/repository-totals",
                    (HttpClient client) => GetRepositoryTotalsAsync(client, gitHubUsername))
                .CacheOutput(CachePolicyName);

            foreach (string repository in repositories.Distinct(StringComparer.Ordinal))
            {
                string resource = repository;
                string latestReleaseResource = $"{resource}/releases/latest";

                MapResource(application, resource, resource);
                MapResource(application, latestReleaseResource, latestReleaseResource);
            }
        }

        private static void MapResource(
            WebApplication application,
            string route,
            string resource)
            => application.MapGet(
                $"/api/github/{route}",
                (HttpClient client) => ProxyResourceAsync(client, resource))
                .CacheOutput(CachePolicyName);

        private static async Task<IResult> ProxyResourceAsync(
            HttpClient client,
            string resource)
        {
            using HttpResponseMessage response = await client.GetAsync(resource);

            if (response.StatusCode is HttpStatusCode.NotFound)
            {
                return Results.Json((object?)null);
            }

            if (!response.IsSuccessStatusCode)
            {
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            string responseBody = await response.Content.ReadAsStringAsync();

            using JsonDocument document = JsonDocument.Parse(responseBody);

            return Results.Json(document.RootElement.Clone());
        }

        private static async Task<IResult> GetRepositoryTotalsAsync(
            HttpClient client,
            string gitHubUsername)
        {
            long stars = 0;
            long forks = 0;
            int repositoryCount;
            int page = 1;

            do
            {
                string pageNumber = page.ToString(CultureInfo.InvariantCulture);
                string resource = $"users/{gitHubUsername}/repos?per_page={RepositoryPageSize}&page={pageNumber}";
                using HttpResponseMessage response = await client.GetAsync(resource);

                if (response.StatusCode is HttpStatusCode.NotFound)
                {
                    return Results.Json(new { stars, forks });
                }

                if (!response.IsSuccessStatusCode)
                {
                    return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
                }

                string responseBody = await response.Content.ReadAsStringAsync();

                using JsonDocument document = JsonDocument.Parse(responseBody);
                repositoryCount = document.RootElement.GetArrayLength();

                foreach (JsonElement repository in document.RootElement.EnumerateArray())
                {
                    stars += repository.GetProperty("stargazers_count").GetInt64();
                    forks += repository.GetProperty("forks_count").GetInt64();
                }

                page++;
            }
            while (repositoryCount == RepositoryPageSize);

            return Results.Json(new { stars, forks });
        }
    }
}
