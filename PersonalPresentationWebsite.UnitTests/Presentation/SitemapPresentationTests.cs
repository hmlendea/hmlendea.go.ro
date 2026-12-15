using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

using PersonalPresentationWebsite.Presentation;

namespace PersonalPresentationWebsite.UnitTests.Presentation
{
    [TestFixture]
    public sealed class SitemapPresentationTests
    {
        private static readonly string[] expectedLocations =
        [
            "https://example.com/",
            "https://example.com/funding/"
        ];

        private static string SiteUrl => "https://example.com";

        [Test]
        public void GivenASiteUrl_WhenBuildingTheSitemap_ThenEveryPublicRouteIsListed()
        {
            XDocument sitemapDocument = XDocument.Parse(
                SitemapPresentation.SitemapDocument(SiteUrl));

            IEnumerable<XElement> locationElements = sitemapDocument
                .Descendants()
                .Where(descendant => descendant.Name.LocalName == "loc");

            List<string> locations = locationElements
                .Select(location => location.Value)
                .ToList();

            Assert.That(locations, Is.EqualTo(expectedLocations));
        }

        [TestCase("https://example.com")]
        [TestCase("https://example.com/")]
        public void GivenASiteUrlWithATrailingSlash_WhenBuildingTheSitemap_ThenTheLocationsStayCanonical(
            string siteUrl)
            => Assert.That(
                SitemapPresentation.SitemapDocument(siteUrl),
                Does.Contain("<loc>https://example.com/</loc>"));

        [Test]
        public void GivenASiteUrl_WhenBuildingTheRobotsDocument_ThenItDeclaresTheSitemap()
            => Assert.That(
                SitemapPresentation.RobotsDocument(SiteUrl),
                Does.Contain("Sitemap: https://example.com/sitemap.xml"));
    }
}
