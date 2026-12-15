using System.Collections.Generic;

namespace PersonalPresentationWebsite.Presentation
{
    public static class PortfolioPresentation
    {
        private static readonly HashSet<string> brandIcons =
        [
            "github", "raspberry-pi", "steam"
        ];

        private static readonly HashSet<string> iconsWithoutFixedWidth =
        [
            "compress-arrows-alt"
        ];

        private static readonly HashSet<string> wideFeatureIcons =
        [
            "user-shield"
        ];

        private static readonly HashSet<int> reducedBottomMarginItemPositions =
        [
            7, 9
        ];

        public static string FeatureColumnClass(
            int featureCount,
            string icon)
        {
            if (featureCount == 1)
            {
                if (wideFeatureIcons.Contains(icon))
                {
                    return "col-lg-12 col-md-12 text-center";
                }

                return "col-lg-12 col-md-6 text-center";
            }

            if (featureCount == 2)
            {
                return "col-lg-6 col-md-6 text-center";
            }

            return "col-lg-4 col-md-6 text-center";
        }

        public static string FeatureIconClass(string icon)
            => IconFamily(icon) + " fa-4x fa-" + icon;

        public static string FeatureTextAfterLink(
            string text,
            string linkText)
        {
            int linkStart = text.IndexOf(linkText, System.StringComparison.Ordinal);

            return text[(linkStart + linkText.Length)..];
        }

        public static string FeatureTextBeforeLink(
            string text,
            string linkText)
        {
            int linkStart = text.IndexOf(linkText, System.StringComparison.Ordinal);

            return text[..linkStart];
        }

        public static string GridColumnClass(
            int position,
            int itemCount,
            IEnumerable<string> categories)
        {
            string margin = string.Empty;

            if (reducedBottomMarginItemPositions.Contains(position))
            {
                margin = "mb-5 mb-lg-0 ";
            }
            else if (position < itemCount - 1)
            {
                margin = "mb-5 ";
            }

            return "col-md-6 col-lg-4 "
                + margin
                + "wow animate__animated animate__bounceIn filter "
                + string.Join(" ", categories);
        }

        public static string IconFamily(string icon)
        {
            if (brandIcons.Contains(icon))
            {
                return "fab";
            }

            return "fas";
        }

        public static string LinkIconClass(string icon)
        {
            if (iconsWithoutFixedWidth.Contains(icon))
            {
                return IconFamily(icon) + " fa-" + icon;
            }

            return IconFamily(icon) + " fa-fw fa-" + icon;
        }
    }
}
