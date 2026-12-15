using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.DependencyInjection;

using AngleSharp.Dom;

using Bunit;

using NUnit.Framework;

using NuciDAL.Repositories;

using PersonalPresentationWebsite.Components.Pages;
using PersonalPresentationWebsite.Configuration;
using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.UnitTests.Components.Pages
{
    [TestFixture]
    public sealed class HomeTests
    {
        private static readonly string[] sectionIdentifiers =
        [
            "#impact", "#about", "#portfolio", "#skills", "#timeline", "#contact"
        ];

        private static readonly string[] impactFigureIdentifiers =
        [
            "#impact-stars", "#impact-followers", "#impact-repos", "#impact-forks",
            "#impact-prs", "#impact-issues", "#impact-commits"
        ];

        private static readonly string[] expectedSteamAddresses =
        [
            "https://steamcommunity.com/profiles/76561190000000000",
            "https://steamcommunity.com/profiles/76561190000000000/myworkshopfiles"
        ];

        private static readonly string[] expectedTimelineTitles =
        [
            "Consultant at Example Corp", "Internship at Example Corp", "Junior at Example Corp"
        ];

        private static readonly string[] expectedAboutParagraphs =
        [
            "First about paragraph.", "Second about paragraph.", "Third about paragraph.",
            "Fourth about paragraph."
        ];

        private static readonly string[] expectedAboutColumnTexts =
        [
            "First about paragraph.Second about paragraph.",
            "Third about paragraph.Fourth about paragraph."
        ];

        private static readonly string[] expectedTimelineItemClasses =
        [
            "", "timeline-inverted", ""
        ];

        private static readonly string[] expectedTimelineBadgeClasses =
        [
            "timeline-badge warning", "timeline-badge info", "timeline-badge success"
        ];

        private BunitContext testContext = null!;

        [SetUp]
        public void SetUp()
        {
            testContext = new BunitContext();
            testContext.Services.AddSingleton<IFileRepository<PortfolioItemDataObject>>(
                new InMemoryPortfolioRepository());
            testContext.Services.AddSingleton<IFileRepository<SkillCategoryDataObject>>(
                new InMemorySkillsRepository(SampleSkillsData()));
            testContext.Services.AddSingleton<IFileRepository<TimelineEventDataObject>>(
                new InMemoryTimelineRepository(SampleTimelineEvents()));
            testContext.Services.AddSingleton(SampleProfile());
            testContext.Services.AddSingleton(
                new GitHubSettings { RegistrationDate = "2020-01-15" });
        }

        [TearDown]
        public void TearDown() => testContext.Dispose();

        [Test]
        public void GivenTheHomePage_WhenRendering_ThenEverySectionIsPresent()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            Assert.That(component.FindAll("section.page-section"), Has.Count.EqualTo(6));

            foreach (string sectionIdentifier in sectionIdentifiers)
            {
                Assert.That(component.Find(sectionIdentifier), Is.Not.Null);
            }
        }

        [Test]
        public void GivenTheHomePage_WhenRendering_ThenTheNavigationTargetsEverySection()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            Assert.That(component.FindAll("#mainNav .nav-link"), Has.Count.EqualTo(6));

            foreach (string sectionIdentifier in sectionIdentifiers)
            {
                Assert.That(
                    component.Find($"#mainNav .nav-link[href='{sectionIdentifier}']"),
                    Is.Not.Null);
            }
        }

        [Test]
        public void GivenTheHomePage_WhenRendering_ThenTheImpactCaptionUsesTheRegistrationDate()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            Assert.That(
                component.Find(".impact-caption").TextContent.Trim(),
                Is.EqualTo("Since January 2020"));
        }

        [Test]
        public void GivenTheHomePage_WhenRendering_ThenTheImpactFiguresStartUnresolved()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            foreach (string figureIdentifier in impactFigureIdentifiers)
            {
                Assert.That(component.Find(figureIdentifier).TextContent.Trim(), Is.EqualTo("—"));
            }
        }

        [Test]
        public void GivenTheHomePage_WhenRendering_ThenThePortfolioOffersEveryFilterAndProject()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(component.FindAll("#portfolio .filter-button"), Has.Count.EqualTo(6));
                Assert.That(component.FindAll("#portfolio-gallery .portfolio-item"), Has.Count.EqualTo(16));
                Assert.That(component.FindAll(".portfolio-modal"), Has.Count.EqualTo(16));
            }
        }

        [Test]
        public void GivenSkillsData_WhenRenderingTheHomePage_ThenOnlyPresentSkillsAreDisplayed()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(
                    component.FindAll(".skill-tag").Select(skillTag => skillTag.TextContent.Trim()),
                    Has.Member("C#C#Primary language.★★★★★\u2002Expert")
                        .And.Member("Reliability"));
                Assert.That(component.Find("#skills").TextContent, Does.Not.Contain("Bash"));
                Assert.That(
                    component.Find("#skills").TextContent,
                    Does.Not.Contain("Critical Thinking"));
                Assert.That(component.FindAll(".skill-category"), Has.Count.EqualTo(2));
            }
        }

        [Test]
        public void GivenAProfile_WhenRenderingTheHomePage_ThenIdentityAndContactsAreDisplayed()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(
                    component.Find(".masthead-heading").TextContent.Trim(),
                    Is.EqualTo("Tux the Penguin"));
                Assert.That(
                    component.Find(".masthead-avatar").GetAttribute("src"),
                    Is.EqualTo("https://example.com/avatar.png"));
                Assert.That(
                    component.Find("#contact").TextContent,
                    Does.Contain("tux@example.com"));
                Assert.That(
                    component.Find("#contact").TextContent,
                    Does.Contain("@tux (Signal)"));
                Assert.That(
                    component.Find("#contact").TextContent,
                    Does.Contain("Cluj-Napoca, Romania"));
                Assert.That(component.FindAll("#contact .row"), Has.Count.EqualTo(3));
            }
        }

        [Test]
        public void GivenAProfile_WhenRenderingTheHomePage_ThenSocialAndWorkLinksAreDerivedFromTheIdentifiers()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(
                    component.Find(".icoMastodon").GetAttribute("href"),
                    Is.EqualTo("https://mastodon.example/@tux"));
                Assert.That(
                    component.Find(".icoPixelfed").GetAttribute("href"),
                    Is.EqualTo("https://pixelfed.social/@tux"));
                Assert.That(
                    component.Find(".icoLinkedIn").GetAttribute("href"),
                    Is.EqualTo("https://linkedin.com/in/tux-the-penguin"));
                Assert.That(
                    component.FindAll(".icoSteam").Select(link => link.GetAttribute("href")),
                    Is.EqualTo(expectedSteamAddresses));
                Assert.That(
                    component.Find(".icoGitHub").GetAttribute("href"),
                    Is.EqualTo("https://github.com/tux"));
                Assert.That(
                    component.Find(".icoDeviantArt").GetAttribute("href"),
                    Is.EqualTo("https://tuxart.deviantart.com"));
                Assert.That(
                    component.Find(".icoNexus").GetAttribute("href"),
                    Is.EqualTo("https://next.nexusmods.com/profile/TuxFan/mods?sortBy=downloads"));
            }
        }

        [Test]
        public void GivenAProfile_WhenRenderingTheHomePage_ThenGitHubImpactAndSourceLinksUseTheUsername()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(
                    component.Find(".impact-stat-link[href*='tab=followers']").GetAttribute("href"),
                    Is.EqualTo("https://github.com/tux?tab=followers"));
                Assert.That(
                    component.FindAll(".impact-stat-link").Select(link => link.GetAttribute("href")),
                    Does.Contain("https://github.com/search?q=author%3Atux&type=pullrequests"));
                Assert.That(
                    component.Find(".copyright a").GetAttribute("href"),
                    Is.EqualTo("https://github.com/tux/personal-presentation-website"));
            }
        }

        [Test]
        public void GivenTheHomePage_WhenRendering_ThenEveryProjectModalIsReachableFromTheGallery()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            foreach (IElement modal in component.FindAll(".portfolio-modal"))
            {
                using (Assert.EnterMultipleScope())
                {
                    Assert.That(
                        component.Find($"#portfolio-gallery [data-bs-target='#{modal.Id}']"),
                        Is.Not.Null);
                    Assert.That(
                        component.Find($"#{modal.Id} .portfolio-modal-title").TextContent.Trim(),
                        Is.Not.Empty);
                }
            }
        }

        [Test]
        public void GivenAProfile_WhenRenderingTheHomePage_ThenTypewriterPhrasesAndAboutParagraphsAreDisplayed()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(
                    component.Find(".typewrite").GetAttribute("data-type"),
                    Is.EqualTo("[\"First phrase\",\"Second phrase\"]"));
                Assert.That(
                    component.FindAll("#about .row > div")
                        .Select(column => column.TextContent.Trim()),
                    Is.EqualTo(expectedAboutColumnTexts));
                Assert.That(
                    component.FindAll("#about p").Select(paragraph => paragraph.TextContent.Trim()),
                    Is.EqualTo(expectedAboutParagraphs));
            }
        }

        [Test]
        public void GivenTimelineData_WhenRenderingTheHomePage_ThenEventsAreDisplayedInDescendingDateOrder()
        {
            IRenderedComponent<Home> component = testContext.Render<Home>();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(component.FindAll("#timeline .timeline > li"), Has.Count.EqualTo(3));
                Assert.That(
                    component.FindAll(".timeline-title")
                        .Select(headingElement => headingElement.TextContent.Trim()),
                    Is.EqualTo(expectedTimelineTitles));
                Assert.That(
                    component.FindAll("#timeline .timeline > li")
                        .Select(listItemElement => listItemElement.GetAttribute("class")),
                    Is.EqualTo(expectedTimelineItemClasses));
                Assert.That(
                    component.FindAll(".timeline-badge")
                        .Select(badgeElement => badgeElement.GetAttribute("class")),
                    Is.EqualTo(expectedTimelineBadgeClasses));
                Assert.That(
                    component.Find("#timeline").TextContent,
                    Does.Contain("5 May, 2016")
                        .And.Contain("First role description."));
            }
        }

        private static IEnumerable<TimelineEventDataObject> SampleTimelineEvents()
            =>
            [
                new TimelineEventDataObject
                {
                    Id = "senior",
                    Title = "Consultant at Example Corp",
                    Date = "2025-01-01",
                    Description = "Latest description.",
                    Type = "award"
                },
                new TimelineEventDataObject
                {
                    Id = "internship",
                    Title = "Internship at Example Corp",
                    Date = "2016-05-05",
                    Description = "First role description.",
                    Type = "work"
                },
                new TimelineEventDataObject
                {
                    Id = "junior",
                    Title = "Junior at Example Corp",
                    Date = "2014-01-01",
                    Description = "Middle description.",
                    Type = "certification"
                }
            ];

        private static SkillCategoryDataObject SampleSkillsData()
            => new()
            {
                Id = "main",
                Categories =
                [
                    new SkillCategoryDefinitionDataObject
                    {
                        Key = "programmingLanguages",
                        Icon = "code",
                        Title = "Programming Languages",
                        Skills =
                        [
                            new SkillDataObject
                            {
                                Key = "cSharp",
                                Name = "C#",
                                PopupName = "C#",
                                Description = "Primary language.",
                                Level = 5,
                                LevelText = "Expert"
                            },
                            new SkillDataObject
                            {
                                Key = "bash",
                                Name = "Bash",
                                PopupName = "Bash"
                            }
                        ]
                    },
                    new SkillCategoryDefinitionDataObject
                    {
                        Key = "softSkills",
                        Icon = "people-group",
                        Title = "Soft Skills",
                        Skills =
                        [
                            new SkillDataObject
                            {
                                Key = "reliability",
                                Name = "Reliability",
                                Value = "Reliability"
                            },
                            new SkillDataObject
                            {
                                Key = "criticalThinking",
                                Name = "Critical Thinking"
                            }
                        ]
                    }
                ]
            };

        private static ProfileSettings SampleProfile()
            => new()
            {
                Name = "Tux the Penguin",
                SiteUrl = "https://example.com",
                AvatarUrl = "https://example.com/avatar.png",
                Description = "Software engineer.",
                TypewriterPhrases = ["First phrase", "Second phrase"],
                AboutParagraphs =
                [
                    "First about paragraph.", "Second about paragraph.", "Third about paragraph.",
                    "Fourth about paragraph."
                ],
                EmailAddress = "tux@example.com",
                PhoneNumber = "@tux (Signal)",
                PhoneUrl = "https://signal.me/#eu/example",
                LocationLabel = "Cluj-Napoca, Romania",
                LocationUrl = "https://example.com/maps",
                MastodonHandle = "@tux@mastodon.example",
                PixelfedHandle = "@tux@pixelfed.social",
                LinkedInUsername = "tux-the-penguin",
                SteamProfileId = "76561190000000000",
                NexusModsUsername = "TuxFan",
                GitHubUsername = "tux",
                GitHubSourceRepository = "personal-presentation-website",
                DeviantArtUsername = "tuxart"
            };
    }
}
