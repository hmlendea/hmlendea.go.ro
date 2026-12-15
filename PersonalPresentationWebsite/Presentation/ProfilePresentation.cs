using System;
using System.Globalization;

namespace PersonalPresentationWebsite.Presentation
{
    public static class ProfilePresentation
    {
        public static string RegistrationDateText(string registrationDate)
        {
            if (!DateOnly.TryParseExact(
                    registrationDate,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateOnly parsed))
            {
                return string.Empty;
            }

            return parsed.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
        }
    }
}
