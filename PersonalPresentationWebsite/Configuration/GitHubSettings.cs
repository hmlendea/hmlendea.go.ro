using System;
using System.Globalization;

namespace PersonalPresentationWebsite.Configuration
{
    public sealed class GitHubSettings
    {
        public static string SectionName => "gitHub";

        public string RegistrationDate { get; set; } = string.Empty;

        public string RegistrationDateLabel
        {
            get
            {
                if (!DateOnly.TryParseExact(
                        RegistrationDate,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateOnly registrationDate))
                {
                    return string.Empty;
                }

                return registrationDate.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
            }
        }
    }
}
