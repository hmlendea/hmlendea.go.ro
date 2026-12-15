using System;

using NUnit.Framework;

using PersonalPresentationWebsite.Presentation;

namespace PersonalPresentationWebsite.UnitTests.Presentation
{
    [TestFixture]
    public sealed class TimelinePresentationTests
    {
        [TestCase(0, "")]
        [TestCase(1, "timeline-inverted")]
        [TestCase(2, "")]
        [TestCase(17, "timeline-inverted")]
        public void GivenAnIndex_WhenAskingForTheItemClass_ThenOnlyOddIndexesAreInverted(
            int index,
            string expected)
            => Assert.That(TimelinePresentation.ItemClass(index), Is.EqualTo(expected));

        [TestCase(0, "animate__slideInLeft")]
        [TestCase(1, "animate__slideInRight")]
        [TestCase(2, "animate__slideInLeft")]
        [TestCase(17, "animate__slideInRight")]
        public void GivenAnIndex_WhenAskingForThePanelAnimation_ThenItsSideMatchesTheIndex(
            int index,
            string expected)
            => Assert.That(
                TimelinePresentation.PanelAnimationClass(index),
                Is.EqualTo(expected));

        [TestCase("work", "timeline-badge info", "fas fa-briefcase")]
        [TestCase("education", "timeline-badge success", "fas fa-graduation-cap")]
        [TestCase("certification", "timeline-badge success", "fas fa-graduation-cap")]
        [TestCase("award", "timeline-badge warning", "fas fa-trophy")]
        [TestCase("unknown", "timeline-badge success", "fas fa-graduation-cap")]
        [TestCase("", "timeline-badge success", "fas fa-graduation-cap")]
        public void GivenAType_WhenAskingForItsVisuals_ThenThePredefinedComboIsReturned(
            string type,
            string expectedBadgeClass,
            string expectedIconClass)
        {
            Assert.That(TimelinePresentation.BadgeClass(type), Is.EqualTo(expectedBadgeClass));
            Assert.That(TimelinePresentation.IconClass(type), Is.EqualTo(expectedIconClass));
        }

        [TestCase("2025-01-01", "2025")]
        [TestCase("2016-05-05", "5 May, 2016")]
        [TestCase("2020-12-19", "19 December, 2020")]
        [TestCase("2014-01-01", "2014")]
        public void GivenAnIsoDate_WhenAskingForItsText_ThenItIsFormattedForDisplay(
            string date,
            string expected)
            => Assert.That(TimelinePresentation.DateText(date), Is.EqualTo(expected));

        [TestCase("5 May, 2016")]
        [TestCase("2016")]
        [TestCase("2016/05/05")]
        [TestCase("")]
        public void GivenANonIsoDate_WhenParsingIt_ThenTheFormatIsRefused(string date)
            => Assert.That(
                () => TimelinePresentation.ParseDate(date),
                Throws.TypeOf<FormatException>());

        [Test]
        public void GivenAnIsoDate_WhenParsingIt_ThenItsPartsAreRead()
        {
            DateOnly parsed = TimelinePresentation.ParseDate("2016-05-05");

            Assert.That(parsed.Year, Is.EqualTo(2016));
            Assert.That(parsed.Month, Is.EqualTo(5));
            Assert.That(parsed.Day, Is.EqualTo(5));
        }
    }
}
