using System.Collections.Generic;

namespace PersonalPresentationWebsite.Configuration
{
    public sealed class ProfileSettings
    {
        public static string SectionName => "profile";

        public string Name { get; set; } = string.Empty;

        public string SiteUrl { get; set; } = string.Empty;

        public string AvatarUrl { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string EmailAddress { get; set; } = string.Empty;

        public string PhoneLabel { get; set; } = string.Empty;

        public string PhoneUrl { get; set; } = string.Empty;

        public string LocationLabel { get; set; } = string.Empty;

        public string LocationUrl { get; set; } = string.Empty;

        public string MastodonProfileUrl { get; set; } = string.Empty;

        public IEnumerable<ContactChannelSettings> Contacts
            => BuildContacts();

        private IEnumerable<ContactChannelSettings> BuildContacts()
            => [
                .. LinkedContact(
                    "Email Address:",
                    "envelope",
                    EmailAddress,
                    $"mailto:{EmailAddress}"),
                .. LinkedContact(
                    "Phone:",
                    "phone",
                    PhoneLabel,
                    PhoneUrl),
                .. LinkedContact(
                    "Location:",
                    "map-marker",
                    LocationLabel,
                    LocationUrl)
            ];

        private static IEnumerable<ContactChannelSettings> LinkedContact(
            string label,
            string icon,
            string value,
            string url)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return [];
            }

            return
            [
                new ContactChannelSettings
                {
                    Label = label,
                    Icon = icon,
                    Value = value,
                    Url = url
                }
            ];
        }
    }
}
