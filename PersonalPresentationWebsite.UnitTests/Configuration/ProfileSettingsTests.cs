using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using PersonalPresentationWebsite.Configuration;

namespace PersonalPresentationWebsite.UnitTests.Configuration
{
    [TestFixture]
    public sealed class ProfileSettingsTests
    {
        private static readonly string[] contactLabels =
        [
            "Email Address:", "Phone:", "Location:"
        ];

        private static readonly string[] expectedRemainingContactLabels =
        [
            "Phone:", "Location:"
        ];
        [Test]
        public void GivenACompleteProfile_WhenDerivingContacts_ThenEveryChannelIsAvailable()
        {
            IReadOnlyList<ContactChannelSettings> contacts = ConfiguredProfile().Contacts.ToList();

            Assert.That(
                contacts.Select(contact => contact.Label),
                Is.EqualTo(contactLabels));
        }

        [Test]
        public void GivenACompleteProfile_WhenDerivingContacts_ThenTheEmailLinkIsDerivedFromTheAddress()
        {
            ContactChannelSettings email = ConfiguredProfile().Contacts.First();

            Assert.Multiple(() =>
            {
                Assert.That(email.Value, Is.EqualTo("tux@example.com"));
                Assert.That(email.Url, Is.EqualTo("mailto:tux@example.com"));
                Assert.That(email.Icon, Is.EqualTo("envelope"));
            });
        }

        [Test]
        public void GivenNoContactConfigured_WhenDerivingContacts_ThenNoChannelIsAvailable()
            => Assert.That(new ProfileSettings().Contacts, Is.Empty);

        [TestCase("")]
        [TestCase("   ")]
        public void GivenAMissingContactValue_WhenDerivingContacts_ThenTheChannelIsSkipped(string emailAddress)
        {
            ProfileSettings profile = ConfiguredProfile();
            profile.EmailAddress = emailAddress;

            Assert.That(
                profile.Contacts.Select(contact => contact.Label),
                Is.EqualTo(expectedRemainingContactLabels));
        }

        private static ProfileSettings ConfiguredProfile()
            => new()
            {
                Name = "Tux the Penguin",
                SiteUrl = "https://example.com",
                EmailAddress = "tux@example.com",
                PhoneLabel = "@tux (Signal)",
                PhoneUrl = "https://signal.me/#eu/example",
                LocationLabel = "Cluj-Napoca, Romania",
                LocationUrl = "https://example.com/maps"
            };
    }
}
