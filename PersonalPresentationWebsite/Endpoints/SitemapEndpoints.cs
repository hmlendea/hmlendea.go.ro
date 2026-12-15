using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

using PersonalPresentationWebsite.Configuration;
using PersonalPresentationWebsite.Presentation;

namespace PersonalPresentationWebsite.Endpoints
{
    public static class SitemapEndpoints
    {
        public static string CachePolicyName => "Sitemap";

        private static string SitemapContentType => "application/xml";

        private static string RobotsContentType => "text/plain";

        public static void MapSitemapEndpoints(
            this WebApplication application,
            ProfileSettings profileSettings)
        {
            string siteUrl = profileSettings.SiteUrl;

            application
                .MapGet(
                    "/sitemap.xml",
                    () => Results.Text(SitemapPresentation.SitemapDocument(siteUrl), SitemapContentType))
                .CacheOutput(CachePolicyName);
            application
                .MapGet(
                    "/robots.txt",
                    () => Results.Text(SitemapPresentation.RobotsDocument(siteUrl), RobotsContentType))
                .CacheOutput(CachePolicyName);
        }
    }
}
