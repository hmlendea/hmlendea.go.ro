using System;
using System.Collections.Generic;
using System.IO;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using NUnit.Framework;

using NuciDAL.Repositories;

using PersonalPresentationWebsite.Configuration;
using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.IntegrationTests.Configuration
{
    [TestFixture]
    public sealed class DataStoreSettingsTests
    {
        private static readonly string contentRootPath = Path.Combine(
            Path.GetTempPath(),
            "personal-presentation-data-store-tests");

        [Test]
        public void GivenConfigurationValues_WhenAddingSingletonConfigurations_ThenTheDataStoreSettingsAreRegistered()
        {
            IServiceCollection services = new ServiceCollection();
            services.AddSingletonConfigurations(BuildConfiguration(
            [
                new KeyValuePair<string, string?>("dataStore:portfolioPath", "Data/portfolio.json"),
                new KeyValuePair<string, string?>("dataStore:skillsPath", "Data/skills.json"),
                new KeyValuePair<string, string?>("dataStore:timelinePath", "Data/timeline.json")
            ]));

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            Assert.That(
                serviceProvider.GetRequiredService<IOptionsMonitor<DataStoreSettings>>().CurrentValue.PortfolioPath,
                Is.EqualTo("Data/portfolio.json"));
            Assert.That(
                serviceProvider.GetRequiredService<DataStoreSettings>().SkillsPath,
                Is.EqualTo("Data/skills.json"));
            Assert.That(
                serviceProvider.GetRequiredService<DataStoreSettings>().TimelinePath,
                Is.EqualTo("Data/timeline.json"));
        }

        [TestCase("dataStore:portfolioPath")]
        [TestCase("DataStore:PortfolioPath")]
        [TestCase("DATASTORE:PORTFOLIOPATH")]
        public void GivenThePortfolioPathInAnyCasing_WhenBinding_ThenItIsRead(string configurationKey)
        {
            DataStoreSettings settings = BindDataStoreSettings(
                configurationKey,
                "Data/custom-portfolio.json");

            Assert.That(settings.PortfolioPath, Is.EqualTo("Data/custom-portfolio.json"));
        }

        [Test]
        public void GivenARelativePortfolioPath_WhenResolvingTheRepository_ThenTheStoreIsRootedAtTheContentRoot()
        {
            string storeDirectory = Path.Combine(Path.GetTempPath(), "personal-presentation-data-store-tests", "Data");
            Directory.CreateDirectory(storeDirectory);
            File.WriteAllText(Path.Combine(storeDirectory, "custom-portfolio.json"), "[]");

            using ServiceProvider serviceProvider = BuildServiceProvider(
                "dataStore:portfolioPath",
                "Data/custom-portfolio.json");

            Assert.That(
                serviceProvider.GetRequiredService<IFileRepository<PortfolioItemDataObject>>(),
                Is.Not.Null);
        }

        [Test]
        public void GivenAnAbsolutePortfolioPath_WhenResolvingTheRepository_ThenTheStoreIsUsedAsConfigured()
        {
            string portfolioPath = Path.Combine(
                Path.GetTempPath(),
                "personal-presentation-data-store-tests",
                "custom-portfolio.json");
            Directory.CreateDirectory(Path.GetDirectoryName(portfolioPath)!);
            File.WriteAllText(portfolioPath, "[]");

            using ServiceProvider serviceProvider = BuildServiceProvider(
                "dataStore:portfolioPath",
                portfolioPath);

            Assert.That(
                serviceProvider.GetRequiredService<IFileRepository<PortfolioItemDataObject>>(),
                Is.Not.Null);
        }

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankPortfolioPath_WhenResolvingTheRepository_ThenTheApplicationRefusesToStart(string portfolioPath)
        {
            using ServiceProvider serviceProvider = BuildServiceProvider(
                "dataStore:portfolioPath",
                portfolioPath);

            string paramNameProperty = nameof(ArgumentException.ParamName);

            Assert.That(
                () => serviceProvider.GetRequiredService<IFileRepository<PortfolioItemDataObject>>(),
                Throws.TypeOf<ArgumentException>()
                    .With.Property(paramNameProperty)
                    .EqualTo($"{DataStoreSettings.SectionName}:{nameof(DataStoreSettings.PortfolioPath)}"));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankSkillsPath_WhenResolvingTheRepository_ThenTheApplicationRefusesToStart(string skillsPath)
        {
            using ServiceProvider serviceProvider = BuildServiceProvider(
                "dataStore:skillsPath",
                skillsPath);

            string paramNameProperty = nameof(ArgumentException.ParamName);

            Assert.That(
                () => serviceProvider.GetRequiredService<IFileRepository<SkillCategoryDataObject>>(),
                Throws.TypeOf<ArgumentException>()
                    .With.Property(paramNameProperty)
                    .EqualTo($"{DataStoreSettings.SectionName}:{nameof(DataStoreSettings.SkillsPath)}"));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankTimelinePath_WhenResolvingTheRepository_ThenTheApplicationRefusesToStart(string timelinePath)
        {
            using ServiceProvider serviceProvider = BuildServiceProvider(
                "dataStore:timelinePath",
                timelinePath);

            string paramNameProperty = nameof(ArgumentException.ParamName);

            Assert.That(
                () => serviceProvider.GetRequiredService<IFileRepository<TimelineEventDataObject>>(),
                Throws.TypeOf<ArgumentException>()
                    .With.Property(paramNameProperty)
                    .EqualTo($"{DataStoreSettings.SectionName}:{nameof(DataStoreSettings.TimelinePath)}"));
        }

        private static IConfiguration BuildConfiguration(
            IEnumerable<KeyValuePair<string, string?>> values)
            => new ConfigurationBuilder()
                .AddInMemoryCollection(values)
                .Build();

        private static DataStoreSettings BindDataStoreSettings(
            string configurationKey,
            string configurationValue)
        {
            IConfiguration configuration = BuildConfiguration(
            [
                new KeyValuePair<string, string?>(configurationKey, configurationValue)
            ]);

            DataStoreSettings dataStoreSettings = new();
            configuration
                .GetSection(DataStoreSettings.SectionName)
                .Bind(dataStoreSettings);

            return dataStoreSettings;
        }

        private static ServiceProvider BuildServiceProvider(
            string configurationKey,
            string configurationValue)
        {
            IServiceCollection services = new ServiceCollection();
            services
                .AddSingletonConfigurations(BuildConfiguration(
                [
                    new KeyValuePair<string, string?>(configurationKey, configurationValue)
                ]))
                .AddSingletonDataStores(contentRootPath);

            return services.BuildServiceProvider();
        }
    }
}
