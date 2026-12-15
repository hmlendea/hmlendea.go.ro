using System;
using System.IO;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using NuciDAL.DataObjects;
using NuciDAL.Repositories;

using PersonalPresentationWebsite.Configuration;
using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSingletonConfigurations(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services
                .Configure<DataStoreSettings>(configuration.GetSection(DataStoreSettings.SectionName))
                .AddSingleton(serviceProvider => serviceProvider.GetRequiredService<IOptionsMonitor<DataStoreSettings>>().CurrentValue);

            return services;
        }

        public static IServiceCollection AddSingletonDataStores(
            this IServiceCollection services,
            string contentRootPath)
        {
            services.AddJsonRepository<PortfolioItemDataObject>(
                settings => settings.PortfolioPath,
                nameof(DataStoreSettings.PortfolioPath),
                contentRootPath);
            services.AddJsonRepository<SkillCategoryDataObject>(
                settings => settings.SkillsPath,
                nameof(DataStoreSettings.SkillsPath),
                contentRootPath);
            services.AddJsonRepository<TimelineEventDataObject>(
                settings => settings.TimelinePath,
                nameof(DataStoreSettings.TimelinePath),
                contentRootPath);

            return services;
        }

        private static IServiceCollection AddJsonRepository<TDataObject>(
            this IServiceCollection services,
            Func<DataStoreSettings, string> storePathSelector,
            string propertyName,
            string contentRootPath)
            where TDataObject : EntityBase
            => services.AddSingleton<IFileRepository<TDataObject>>(
                serviceProvider =>
                {
                    DataStoreSettings settings =
                        serviceProvider.GetRequiredService<IOptionsMonitor<DataStoreSettings>>().CurrentValue;

                    return new JsonRepository<TDataObject>(
                        ResolveStorePath(
                            propertyName,
                            storePathSelector(settings),
                            contentRootPath));
                });

        private static string ResolveStorePath(
            string propertyName,
            string storePath,
            string contentRootPath)
        {
            if (string.IsNullOrWhiteSpace(storePath))
            {
                throw new ArgumentException(
                    "A data store path must be configured.",
                    $"{DataStoreSettings.SectionName}:{propertyName}");
            }

            if (Path.IsPathFullyQualified(storePath))
            {
                return Path.GetFullPath(storePath);
            }

            return Path.GetFullPath(Path.Combine(contentRootPath, storePath));
        }
    }
}
