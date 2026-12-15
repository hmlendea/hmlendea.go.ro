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

        private static readonly string[] socialLinkNames =
        [
            "Mastodon", "Pixelfed", "LinkedIn", "Steam"
        ];

        private static readonly string[] expectedSocialAddresses =
        [
            "https://mastodon.example/@tux",
            "https://pixelfed.social/@tux",
            "https://linkedin.com/in/tux-the-penguin",
            "https://steamcommunity.com/profiles/76561190000000000"
        ];

        private static readonly string[] workLinkNames =
        [
            "GitHub", "DeviantArt", "Steam", "Nexus Mods"
        ];

        private static readonly string[] expectedWorkAddresses =
        [
            "https://github.com/tux",
            "https://tuxart.deviantart.com",
            "https://steamcommunity.com/profiles/76561190000000000/myworkshopfiles",
            "https://next.nexusmods.com/profile/TuxFan/mods?sortBy=downloads"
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

        [Test]
        public void GivenACompleteProfile_WhenDerivingSocialLinks_ThenEveryLinkIsAvailable()
        {
            IReadOnlyList<SocialLinkSettings> socialLinks = ConfiguredProfile().SocialLinks.ToList();

            Assert.That(
                socialLinks.Select(socialLink => socialLink.Name),
                Is.EqualTo(socialLinkNames));
        }

        [Test]
        public void GivenACompleteProfile_WhenDerivingSocialLinks_ThenTheAddressesAreBuiltFromTheIdentifiers()
        {
            IReadOnlyList<SocialLinkSettings> socialLinks = ConfiguredProfile().SocialLinks.ToList();

            Assert.That(
                socialLinks.Select(socialLink => socialLink.Url),
                Is.EqualTo(expectedSocialAddresses));
        }

        [Test]
        public void GivenACompleteProfile_WhenDerivingWorkLinks_ThenTheAddressesAreBuiltFromTheIdentifiers()
        {
            IReadOnlyList<SocialLinkSettings> workLinks = ConfiguredProfile().WorkLinks.ToList();

            Assert.Multiple(() =>
            {
                Assert.That(
                    workLinks.Select(workLink => workLink.Name),
                    Is.EqualTo(workLinkNames));
                Assert.That(
                    workLinks.Select(workLink => workLink.Url),
                    Is.EqualTo(expectedWorkAddresses));
            });
        }

        [Test]
        public void GivenNoSocialIdentifierConfigured_WhenDerivingLinks_ThenNoLinkIsAvailable()
            => Assert.That(new ProfileSettings().SocialLinks.Concat(new ProfileSettings().WorkLinks), Is.Empty);

        [TestCase("@tux@pixelfed.social")]
        [TestCase("tux@pixelfed.social")]
        public void GivenAPixelfedHandle_WhenDerivingSocialLinks_ThenTheAddressIsDerivedFromTheHandle(string pixelfedHandle)
        {
            ProfileSettings profile = ConfiguredProfile();
            profile.PixelfedHandle = pixelfedHandle;

            Assert.That(
                profile.SocialLinks.Single(socialLink => socialLink.Name == "Pixelfed").Url,
                Is.EqualTo("https://pixelfed.social/@tux"));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("@tux")]
        [TestCase("tux@")]
        [TestCase("@pixelfed.social")]
        public void GivenAMalformedHandle_WhenDerivingSocialLinks_ThenTheLinkIsSkipped(string mastodonHandle)
        {
            ProfileSettings profile = ConfiguredProfile();
            profile.MastodonHandle = mastodonHandle;

            Assert.That(
                profile.SocialLinks.Select(socialLink => socialLink.Name),
                Does.Not.Contain("Mastodon"));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void GivenAMissingSocialIdentifier_WhenDerivingSocialLinks_ThenTheLinkIsSkipped(string linkedInUsername)
        {
            ProfileSettings profile = ConfiguredProfile();
            profile.LinkedInUsername = linkedInUsername;

            Assert.That(
                profile.SocialLinks.Select(socialLink => socialLink.Name),
                Does.Not.Contain("LinkedIn"));
        }

        private static ProfileSettings ConfiguredProfile()
            => new()
            {
                Name = "Tux the Penguin",
                SiteUrl = "https://example.com",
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
                DeviantArtUsername = "tuxart"
            };
    }
}
