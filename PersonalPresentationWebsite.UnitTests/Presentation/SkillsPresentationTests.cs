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
        public void GivenPresentAndNullAndMissingSkills_WhenListingVisibleSkills_ThenOnlyPresentSkillsAreVisible()
        {
            IEnumerable<SkillDefinition> visible = SkillsPresentation.VisibleSkills(
                CategoryFor("programmingLanguages"),
                SampleData());

            Assert.That(
                visible.Select(skill => skill.Key),
                Is.EqualTo(expectedProgrammingLanguageKeys));
        }

        [Test]
        public void GivenANullSoftSkillValue_WhenListingVisibleSkills_ThenItIsOmitted()
        {
            IEnumerable<SkillDefinition> visible = SkillsPresentation.VisibleSkills(
                CategoryFor("softSkills"),
                SampleData());

            Assert.That(
                visible.Select(skill => skill.Key),
                Is.EqualTo(expectedSoftSkillKeys));
        }

        [Test]
        public void GivenNoSkillsData_WhenListingVisibleSkills_ThenNoSkillIsVisible()
            => Assert.That(
                SkillsPresentation.VisibleSkills(CategoryFor("programmingLanguages"), null),
                Is.Empty);

        [Test]
        public void GivenACategoryWithoutValues_WhenListingVisibleSkills_ThenNoSkillIsVisible()
            => Assert.That(
                SkillsPresentation.VisibleSkills(CategoryFor("cloudAndDevOps"), SampleData()),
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
        public void GivenSkills_WhenReadingTheirValues_ThenNullAndMissingValuesAreDistinguished()
        {
            SkillCategoryDataObject data = SampleData();
            SkillCategoryDefinition category = CategoryFor("programmingLanguages");

            using (Assert.EnterMultipleScope())
            {
                Assert.That(
                    SkillsPresentation.LevelFor(category, "cSharp", data)?.Description,
                    Is.EqualTo("Primary language."));
                Assert.That(
                    SkillsPresentation.LevelFor(category, "bash", data),
                    Is.Null);
                Assert.That(
                    SkillsPresentation.LevelFor(category, "sql", data),
                    Is.Null);
            }
        }

        private static SkillCategoryDataObject SampleData()
            => new()
            {
                Id = "main",
                ProgrammingLanguages = new Dictionary<string, SkillLevelDataObject?>
                {
                    ["cSharp"] = new SkillLevelDataObject
                    {
                        Description = "Primary language.",
                        Level = 5,
                        LevelText = "Expert"
                    },
                    ["bash"] = null,
                    ["python"] = new SkillLevelDataObject
                    {
                        Description = "Scripting.",
                        Level = 2,
                        LevelText = "Intermediate"
                    }
                },
                SoftSkills = new Dictionary<string, string?>
                {
                    ["reliability"] = "Reliability",
                    ["criticalThinking"] = null
                },
                Certifications = new Dictionary<string, SkillLevelDataObject?>
                {
                    ["microsoftMcsd70483"] = new SkillLevelDataObject
                    {
                        Description = "Programming in C#.",
                        LevelText = "Microsoft"
                    }
                }
            };

        private static SkillCategoryDefinition CategoryFor(string key)
            => SkillsPresentation.Categories.First(category => category.Key == key);
    }
}
