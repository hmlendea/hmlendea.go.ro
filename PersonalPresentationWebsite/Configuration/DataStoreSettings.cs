using System;
using System.IO;

namespace PersonalPresentationWebsite.Configuration
{
    public sealed class DataStoreSettings
    {
        public static string SectionName => "dataStore";

        public string PortfolioPath { get; set; } = string.Empty;

        public string ResolvePortfolioPath(string contentRootPath)
        {
            if (string.IsNullOrWhiteSpace(PortfolioPath))
            {
                throw new ArgumentException(
                    "The portfolio data store path must be configured.",
                    $"{SectionName}:{nameof(PortfolioPath)}");
            }

            if (Path.IsPathFullyQualified(PortfolioPath))
            {
                return Path.GetFullPath(PortfolioPath);
            }

            return Path.GetFullPath(Path.Combine(contentRootPath, PortfolioPath));
        }
    }
}
