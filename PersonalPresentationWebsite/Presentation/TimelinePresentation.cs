using System;
using System.Globalization;

namespace PersonalPresentationWebsite.Presentation
{
    public static class TimelinePresentation
    {
        public static string BadgeClass(string type)
            => "timeline-badge " + BadgeFor(type);

        public static string IconClass(string type)
            => "fas fa-" + IconFor(type);

        public static string ItemClass(int index)
        {
            if (index % 2 == 0)
            {
                return string.Empty;
            }

            return "timeline-inverted";
        }

        public static string PanelAnimationClass(int index)
        {
            if (index % 2 == 0)
            {
                return "animate__slideInLeft";
            }

            return "animate__slideInRight";
        }

        public static DateOnly ParseDate(string date)
            => DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        public static string DateText(string date)
        {
            DateOnly parsed = ParseDate(date);

            if (parsed.Month == 1 && parsed.Day == 1)
            {
                return parsed.ToString("yyyy", CultureInfo.InvariantCulture);
            }

            return parsed.ToString("d MMMM, yyyy", CultureInfo.InvariantCulture);
        }

        private static string BadgeFor(string type)
            => type switch
            {
                "work" => "info",
                "award" => "warning",
                _ => "success"
            };

        private static string IconFor(string type)
            => type switch
            {
                "work" => "briefcase",
                "award" => "trophy",
                _ => "graduation-cap"
            };
    }
}
