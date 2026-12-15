using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using NuciDAL.Repositories;
using NuciWeb.HTTP;

using PersonalPresentationWebsite.Components;
using PersonalPresentationWebsite.Configuration;
using PersonalPresentationWebsite.DataAccess;
using PersonalPresentationWebsite.Endpoints;

namespace PersonalPresentationWebsite
{
    public static class Program
    {
        private static int MinimumCacheDurationInMinutes => 30;

        private static int DefaultCacheDurationInMinutes => 30;

        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            int cacheDurationInMinutes = builder.Configuration.GetValue<int>(
                GitHubSettingsKeys.CacheDurationInMinutes,
                DefaultCacheDurationInMinutes
            );

            if (cacheDurationInMinutes < MinimumCacheDurationInMinutes)
            {
                throw new ArgumentOutOfRangeException(
                    GitHubSettingsKeys.CacheDurationInMinutes,
                    "GitHub cache duration must be at least 30 minutes."
                );
            }

            RegisterServices(builder, cacheDurationInMinutes);

            WebApplication app = builder.Build();

            ConfigurePipeline(app);

            app.Run();
        }

        private static void RegisterServices(
            WebApplicationBuilder builder,
            int cacheDurationInMinutes)
        {
            IConfiguration configuration = builder.Configuration;
            string contentRootPath = builder.Environment.ContentRootPath;
            builder.Services
                .AddSingletonConfigurations(configuration)
                .AddSingletonDataStores(contentRootPath);
            builder.Services.AddRazorComponents();

            RegisterOutputCaching(builder, cacheDurationInMinutes);
            RegisterSettings(builder);
            RegisterGitHubClient(builder);
        }

        private static void RegisterOutputCaching(
            WebApplicationBuilder builder,
            int cacheDurationInMinutes)
            => builder.Services.AddOutputCache(options =>
            {
                options.AddPolicy(
                    GitHubEndpoints.CachePolicyName,
                    policy => policy.Expire(TimeSpan.FromMinutes(cacheDurationInMinutes)).SetVaryByQuery([])
                );
                options.AddPolicy(
                    SitemapEndpoints.CachePolicyName,
                    policy => policy.Expire(TimeSpan.FromMinutes(cacheDurationInMinutes))
                );
            });

        private static void RegisterSettings(WebApplicationBuilder builder)
        {
            FundingSettings fundingSettings = new();
            builder.Configuration
                .GetSection(FundingSettings.SectionName)
                .Bind(fundingSettings);
            builder.Services.AddSingleton(fundingSettings);

            ProfileSettings profileSettings = new();
            builder.Configuration
                .GetSection(ProfileSettings.SectionName)
                .Bind(profileSettings);
            builder.Services.AddSingleton(profileSettings);

            GitHubSettings gitHubSettings = new();
            builder.Configuration
                .GetSection(GitHubSettings.SectionName)
                .Bind(gitHubSettings);
            builder.Services.AddSingleton(gitHubSettings);
        }

        private static void RegisterGitHubClient(WebApplicationBuilder builder)
            => builder.Services.AddSingleton<HttpClient>(services =>
            {
                HttpClient client = HttpClientCreator.Create();
                client.BaseAddress = new Uri("https://api.github.com/");
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

                return client;
            });

        private static void ConfigurePipeline(WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();
            app.UseOutputCache();

            ProfileSettings profileSettings =
                app.Services.GetRequiredService<ProfileSettings>();
            IFileRepository<PortfolioItemDataObject> portfolioRepository =
                app.Services.GetRequiredService<IFileRepository<PortfolioItemDataObject>>();
            IEnumerable<string> gitHubRepositories = portfolioRepository.GetAll()
                .SelectMany(portfolioItem => portfolioItem.GithubRepositories)
                .Select(repository => $"repos/{repository.Repository}");

            app.MapGitHubEndpoints(profileSettings, gitHubRepositories);
            app.MapSitemapEndpoints(profileSettings);
            app.MapStaticAssets();
            app.MapRazorComponents<App>();
        }
    }
}
