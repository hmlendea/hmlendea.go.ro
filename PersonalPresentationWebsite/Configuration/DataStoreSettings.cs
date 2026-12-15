using System;
using System.IO;

namespace PersonalPresentationWebsite.Configuration
{
    public sealed class DataStoreSettings
    {
        public static string SectionName => "dataStore";

        public string PortfolioPath { get; set; } = string.Empty;

        public string SkillsPath { get; set; } = string.Empty;

        public string ResolvePortfolioPath(string contentRootPath)
            => ResolvePath(PortfolioPath, nameof(PortfolioPath), contentRootPath);

        public string ResolveSkillsPath(string contentRootPath)
            => ResolvePath(SkillsPath, nameof(SkillsPath), contentRootPath);

        private string ResolvePath(
            string path,
            string propertyName,
            string contentRootPath)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException(
                    "A data store path must be configured.",
                    $"{SectionName}:{propertyName}");
            }

            if (Path.IsPathFullyQualified(path))
            {
                return Path.GetFullPath(path);
            }

            return Path.GetFullPath(Path.Combine(contentRootPath, path));
        }
    }
}
