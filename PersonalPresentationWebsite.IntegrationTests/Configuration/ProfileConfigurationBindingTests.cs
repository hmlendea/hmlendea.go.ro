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
