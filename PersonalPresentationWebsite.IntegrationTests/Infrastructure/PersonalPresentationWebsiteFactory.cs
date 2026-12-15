using System;
using System.Linq;
using System.Net.Http;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

using NuciDAL.Repositories;

using PersonalPresentationWebsite.Components;
using PersonalPresentationWebsite.Configuration;
using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.IntegrationTests.Infrastructure
{
    internal sealed class PersonalPresentationWebsiteFactory : WebApplicationFactory<App>
    {
        private readonly StubHttpMessageHandler gitHubHandler = new();

        internal StubHttpMessageHandler GitHubHandler => gitHubHandler;

        private static string EnvironmentName => "IntegrationTesting";

        private static string TestRegistrationDate => "2020-01-15";

        private static string TestSourceRepository => "personal-presentation-website";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(EnvironmentName);
            builder.ConfigureLogging(logging => logging.ClearProviders());
            builder.ConfigureServices(services =>
            {
                ApplyTestIdentity(services);
                services.RemoveAll<IFileRepository<PortfolioItemDataObject>>();
                services.AddSingleton<IFileRepository<PortfolioItemDataObject>>(
                    new InMemoryPortfolioRepository());
                services.RemoveAll<HttpClient>();

                HttpClient client = new(gitHubHandler, disposeHandler: false)
                {
                    BaseAddress = new Uri("https://api.github.com/")
                };
                client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

                services.AddSingleton(client);
            });
        }

        private static void ApplyTestIdentity(IServiceCollection services)
        {
            ProfileSettings profileSettings = SingleInstance<ProfileSettings>(services);
            profileSettings.GitHubUsername = TestGitHubIdentity.Username;
            profileSettings.GitHubSourceRepository = TestSourceRepository;

            GitHubSettings gitHubSettings = SingleInstance<GitHubSettings>(services);
            gitHubSettings.RegistrationDate = TestRegistrationDate;
        }

        private static TService SingleInstance<TService>(IServiceCollection services)
            where TService : class
        {
            ServiceDescriptor descriptor = services.Single(
                candidate => candidate.ServiceType == typeof(TService));

            return (TService)descriptor.ImplementationInstance!;
        }
    }
}
