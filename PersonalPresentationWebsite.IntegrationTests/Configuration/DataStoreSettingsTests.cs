using System;
using System.Collections.Generic;
using System.IO;

using Microsoft.Extensions.Configuration;

using NUnit.Framework;

using PersonalPresentationWebsite.Configuration;

namespace PersonalPresentationWebsite.IntegrationTests.Configuration
{
    [TestFixture]
    public sealed class DataStoreSettingsTests
    {
        private static readonly string contentRootPath = Path.Combine(
            Path.GetTempPath(),
            "hmlendea-data-store-tests");

        [Test]
        public void GivenARelativePortfolioPath_WhenResolving_ThenItIsRootedAtTheContentRoot()
        {
            DataStoreSettings settings = BindDataStoreSettings(
                "dataStore:portfolioPath",
                "Data/custom-portfolio.json");

            string expectedPath = Path.GetFullPath(
                Path.Combine(contentRootPath, "Data", "custom-portfolio.json"));

            Assert.That(
                settings.ResolvePortfolioPath(contentRootPath),
                Is.EqualTo(expectedPath));
        }

        [Test]
        public void GivenAnAbsolutePortfolioPath_WhenResolving_ThenItIsUsedAsConfigured()
        {
            string portfolioPath = Path.Combine(
                Path.GetTempPath(),
                "hmlendea-data-store-tests",
                "custom-portfolio.json");
            DataStoreSettings settings = BindDataStoreSettings(
                "dataStore:portfolioPath",
                portfolioPath);

            Assert.That(
                settings.ResolvePortfolioPath(contentRootPath),
                Is.EqualTo(Path.GetFullPath(portfolioPath)));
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
        public void GivenARelativeSkillsPath_WhenResolving_ThenItIsRootedAtTheContentRoot()
        {
            DataStoreSettings settings = BindDataStoreSettings(
                "dataStore:skillsPath",
                "Data/custom-skills.json");

            string expectedPath = Path.GetFullPath(
                Path.Combine(contentRootPath, "Data", "custom-skills.json"));

            Assert.That(
                settings.ResolveSkillsPath(contentRootPath),
                Is.EqualTo(expectedPath));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankSkillsPath_WhenResolving_ThenTheApplicationRefusesToStart(string skillsPath)
        {
            DataStoreSettings settings = BindDataStoreSettings(
                "dataStore:skillsPath",
                skillsPath);

            string paramNameProperty = nameof(ArgumentException.ParamName);

            Assert.That(
                () => settings.ResolveSkillsPath(contentRootPath),
                Throws.TypeOf<ArgumentException>()
                    .With.Property(paramNameProperty)
                    .EqualTo($"{DataStoreSettings.SectionName}:{nameof(DataStoreSettings.SkillsPath)}"));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankPortfolioPath_WhenResolving_ThenTheApplicationRefusesToStart(string portfolioPath)
        {
            DataStoreSettings settings = BindDataStoreSettings(
                "dataStore:portfolioPath",
                portfolioPath);

            string paramNameProperty = nameof(ArgumentException.ParamName);

            Assert.That(
                () => settings.ResolvePortfolioPath(contentRootPath),
                Throws.TypeOf<ArgumentException>()
                    .With.Property(paramNameProperty)
                    .EqualTo($"{DataStoreSettings.SectionName}:{nameof(DataStoreSettings.PortfolioPath)}"));
        }

        private static DataStoreSettings BindDataStoreSettings(
            string configurationKey,
            string portfolioPath)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(
                [
                    new KeyValuePair<string, string?>(configurationKey, portfolioPath)
                ])
                .Build();

            DataStoreSettings dataStoreSettings = new();
            configuration
                .GetSection(DataStoreSettings.SectionName)
                .Bind(dataStoreSettings);

            return dataStoreSettings;
        }
    }
}
