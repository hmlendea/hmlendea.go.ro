using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using PersonalPresentationWebsite.DataAccess;
using PersonalPresentationWebsite.Presentation;

namespace PersonalPresentationWebsite.UnitTests.Presentation
{
    [TestFixture]
    public sealed class SkillsPresentationTests
    {
        private static readonly string[] expectedProgrammingLanguageKeys =
        [
            "cSharp", "python"
        ];

        private static readonly string[] expectedSoftSkillKeys =
        [
            "reliability"
        ];

        [Test]
        public void GivenPresentAndEmptySkills_WhenListingVisibleSkills_ThenOnlyPresentSkillsAreVisible()
        {
            IEnumerable<SkillDataObject> visible = SkillsPresentation.VisibleSkills(
                CategoryFor("programmingLanguages", SampleCategories()));

            Assert.That(
                visible.Select(skill => skill.Key),
                Is.EqualTo(expectedProgrammingLanguageKeys));
        }

        [Test]
        public void GivenAnEmptySoftSkillValue_WhenListingVisibleSkills_ThenItIsOmitted()
        {
            IEnumerable<SkillDataObject> visible = SkillsPresentation.VisibleSkills(
                CategoryFor("softSkills", SampleCategories()));

            Assert.That(
                visible.Select(skill => skill.Key),
                Is.EqualTo(expectedSoftSkillKeys));
        }

        [Test]
        public void GivenACategoryWithoutValues_WhenListingVisibleSkills_ThenNoSkillIsVisible()
            => Assert.That(
                SkillsPresentation.VisibleSkills(CategoryFor("cloudAndDevOps", SampleCategories())),
                Is.Empty);

        [TestCase(5, "Expert", "★★★★★\u2002Expert")]
        [TestCase(2, "Intermediate", "★★☆☆☆\u2002Intermediate")]
        [TestCase(1, "Beginner", "★☆☆☆☆\u2002Beginner")]
        [TestCase(null, "Microsoft", "Microsoft")]
        [TestCase(3, null, "★★★☆☆")]
        [TestCase(null, null, "")]
        public void GivenALevel_WhenRenderingItsText_ThenStarsAndLabelAreCombined(
            int? level,
            string? levelText,
            string expected)
            => Assert.That(
                SkillsPresentation.LevelText(level, levelText),
                Is.EqualTo(expected));

        [Test]
        public void GivenSkills_WhenReadingTheirValues_ThenPresentAndEmptyValuesAreDistinguished()
        {
            SkillDataObject cSharp = CategoryFor("programmingLanguages", SampleCategories())
                .Skills.Single(skill => skill.Key == "cSharp");
            SkillDataObject bash = CategoryFor("programmingLanguages", SampleCategories())
                .Skills.Single(skill => skill.Key == "bash");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(cSharp.Description, Is.EqualTo("Primary language."));
                Assert.That(SkillsPresentation.HasSkillValue(cSharp), Is.True);
                Assert.That(SkillsPresentation.HasSkillValue(bash), Is.False);
            }
        }

        private static IEnumerable<SkillCategoryDefinitionDataObject> SampleCategories()
            =>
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
                        },
                        new SkillDataObject
                        {
                            Key = "python",
                            Name = "Python",
                            PopupName = "Python",
                            Description = "Scripting.",
                            Level = 2,
                            LevelText = "Intermediate"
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
                },
                new SkillCategoryDefinitionDataObject
                {
                    Key = "cloudAndDevOps",
                    Icon = "cloud",
                    Title = "Cloud & DevOps",
                    Skills =
                    [
                        new SkillDataObject
                        {
                            Key = "aws",
                            Name = "AWS",
                            PopupName = "AWS"
                        }
                    ]
                },
                new SkillCategoryDefinitionDataObject
                {
                    Key = "certifications",
                    Icon = "certificate",
                    Title = "Certifications",
                    Skills =
                    [
                        new SkillDataObject
                        {
                            Key = "microsoftMcsd70483",
                            Name = "Microsoft MCSD 70-483",
                            PopupName = "Microsoft MCSD 70-483",
                            Description = "Programming in C#.",
                            LevelText = "Microsoft"
                        }
                    ]
                }
            ];

        private static SkillCategoryDefinitionDataObject CategoryFor(
            string key,
            IEnumerable<SkillCategoryDefinitionDataObject> categories)
            => categories.First(category => category.Key == key);
    }
}
