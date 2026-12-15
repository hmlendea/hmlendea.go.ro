using System.Collections.Generic;
using System.Linq;

using Microsoft.Extensions.Configuration;

using NUnit.Framework;

using PersonalPresentationWebsite.Configuration;

namespace PersonalPresentationWebsite.IntegrationTests.Configuration
{
    [TestFixture]
    public sealed class ProfileConfigurationBindingTests
    {
        private static readonly string[] expectedContactLabels =
        [
            "Email Address:", "Location:"
        ];

        private static readonly string[] expectedRemainingContactLabels =
        [
            "Location:"
        ];

        private static readonly string[] expectedSocialNames =
        [
            "Mastodon", "Pixelfed"
        ];

        [TestCase("profile:name", "profile:emailAddress", "profile:locationLabel")]
        [TestCase("Profile:Name", "Profile:EmailAddress", "Profile:LocationLabel")]
        [TestCase("PROFILE:NAME", "PROFILE:EMAILADDRESS", "PROFILE:LOCATIONLABEL")]
        public void GivenProfileValuesInAnyCasing_WhenBinding_ThenIdentityAndContactsAreRead(
            string nameKey,
            string emailKey,
            string locationKey)
        {
            ProfileSettings profileSettings = BindProfileSettings(
                nameKey,
                emailKey,
                locationKey);

            Assert.Multiple(() =>
            {
                Assert.That(profileSettings.Name, Is.EqualTo("Tux the Penguin"));
                Assert.That(profileSettings.EmailAddress, Is.EqualTo("tux@example.com"));
                Assert.That(
                    profileSettings.Contacts.Select(contact => contact.Label),
                    Is.EqualTo(expectedContactLabels));
            });
        }

        [Test]
        public void GivenABlankEmailAddress_WhenBinding_ThenTheEmailContactIsSkipped()
        {
            ProfileSettings profileSettings = BindProfileSettings(
                "profile:name",
                "profile:emailAddress",
                "profile:locationLabel",
                "   ");

            Assert.That(
                profileSettings.Contacts.Select(contact => contact.Label),
                Is.EqualTo(expectedRemainingContactLabels));
        }

        [Test]
        public void GivenSocialIdentifiersInAnyCasing_WhenBinding_ThenSocialLinksAreDerived()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(
                [
                    new KeyValuePair<string, string?>("profile:mastodonHandle", "@tux@mastodon.example"),
                    new KeyValuePair<string, string?>("Profile:PixelfedHandle", "@tux@pixelfed.social"),
                    new KeyValuePair<string, string?>("PROFILE:GITHUBUSERNAME", "tux")
                ])
                .Build();

            ProfileSettings profileSettings = new();
            configuration
                .GetSection(ProfileSettings.SectionName)
                .Bind(profileSettings);

            Assert.Multiple(() =>
            {
                Assert.That(
                    profileSettings.SocialLinks.Select(socialLink => socialLink.Name),
                    Is.EqualTo(expectedSocialNames));
                Assert.That(
                    profileSettings.MastodonUrl(),
                    Is.EqualTo("https://mastodon.example/@tux"));
                Assert.That(
                    profileSettings.SocialLinks.Single(socialLink => socialLink.Name == "Pixelfed").Url,
                    Is.EqualTo("https://pixelfed.social/@tux"));
                Assert.That(
                    profileSettings.WorkLinks.Single().Url,
                    Is.EqualTo("https://github.com/tux"));
            });
        }

        private static ProfileSettings BindProfileSettings(
            string nameKey,
            string emailKey,
            string locationKey)
            => BindProfileSettings(nameKey, emailKey, locationKey, "tux@example.com");

        private static ProfileSettings BindProfileSettings(
            string nameKey,
            string emailKey,
            string locationKey,
            string emailAddress)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(
                [
                    new KeyValuePair<string, string?>(nameKey, "Tux the Penguin"),
                    new KeyValuePair<string, string?>(emailKey, emailAddress),
                    new KeyValuePair<string, string?>(locationKey, "Cluj-Napoca, Romania")
                ])
                .Build();

            ProfileSettings profileSettings = new();
            configuration
                .GetSection(ProfileSettings.SectionName)
                .Bind(profileSettings);

            return profileSettings;
        }
    }
}
