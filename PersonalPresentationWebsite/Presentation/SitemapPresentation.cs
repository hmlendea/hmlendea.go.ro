using System.Collections.Generic;
using System.Text;

namespace PersonalPresentationWebsite.Presentation
{
    public static class SitemapPresentation
    {
        public static IEnumerable<string> IndexedRoutePaths =>
        [
            "/",
            "/funding/"
        ];

        private static string SitemapNamespace => "http://www.sitemaps.org/schemas/sitemap/0.9";

        public static string SitemapDocument(string siteUrl)
        {
            string normalizedSiteUrl = siteUrl.TrimEnd('/');
            StringBuilder builder = new();

            builder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n");
            builder.Append($"<urlset xmlns=\"{SitemapNamespace}\">\n");

            foreach (string routePath in IndexedRoutePaths)
            {
                AppendEntry(builder, normalizedSiteUrl, routePath);
            }

            builder.Append("</urlset>\n");

            return builder.ToString();
        }

        public static string RobotsDocument(string siteUrl)
        {
            string normalizedSiteUrl = siteUrl.TrimEnd('/');
            StringBuilder builder = new();

            builder.Append("User-agent: *\n");
            builder.Append("Allow: /\n");
            builder.Append('\n');
            builder.Append($"Sitemap: {normalizedSiteUrl}/sitemap.xml\n");

            return builder.ToString();
        }

        private static void AppendEntry(
            StringBuilder builder,
            string siteUrl,
            string routePath)
        {
            builder.Append("    <url>\n");
            builder.Append($"        <loc>{siteUrl}{routePath}</loc>\n");
            builder.Append($"        <changefreq>{ChangeFrequencyFor(routePath)}</changefreq>\n");
            builder.Append($"        <priority>{PriorityFor(routePath)}</priority>\n");
            builder.Append("    </url>\n");
        }

        private static string ChangeFrequencyFor(string routePath)
        {
            if (routePath == "/")
            {
                return "monthly";
            }

            return "yearly";
        }

        private static string PriorityFor(string routePath)
        {
            if (routePath == "/")
            {
                return "1.0";
            }

            return "0.3";
        }
    }
}
