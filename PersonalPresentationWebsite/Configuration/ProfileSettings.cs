using System.Collections.Generic;

namespace PersonalPresentationWebsite.Configuration
{
    // Social identifiers are stored without their surrounding URL.
    // Each derived address hard-codes the service-specific remainder of the URL.
    // Mastodon and Pixelfed handles use the form @username@instance.
    public sealed class ProfileSettings
    {
        public static string SectionName => "profile";

        public string Name { get; set; } = string.Empty;

        public string SiteUrl { get; set; } = string.Empty;

        public string AvatarUrl { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<string> TypewriterPhrases { get; set; } = [];

        public List<string> AboutParagraphs { get; set; } = [];

        public string EmailAddress { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string PhoneUrl { get; set; } = string.Empty;

        public string LocationLabel { get; set; } = string.Empty;

        public string LocationUrl { get; set; } = string.Empty;

        public string MastodonHandle { get; set; } = string.Empty;

        public string PixelfedHandle { get; set; } = string.Empty;

        public string LinkedInUsername { get; set; } = string.Empty;

        public string SteamProfileId { get; set; } = string.Empty;

        public string NexusModsUsername { get; set; } = string.Empty;

        public string GitHubUsername { get; set; } = string.Empty;

        public string GitHubSourceRepository { get; set; } = string.Empty;

        public string DeviantArtUsername { get; set; } = string.Empty;

        public IEnumerable<ContactChannelSettings> Contacts
            => BuildContacts();

        public IEnumerable<SocialLinkSettings> SocialLinks
            => BuildSocialLinks();

        public IEnumerable<SocialLinkSettings> WorkLinks
            => BuildWorkLinks();

        public string MastodonUrl()
            => HandleUrl(MastodonHandle);

        public string GitHubSourceUrl()
        {
            if (string.IsNullOrWhiteSpace(GitHubSourceRepository))
            {
                return string.Empty;
            }

            return $"https://github.com/{GitHubUsername}/{GitHubSourceRepository}";
        }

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
                    PhoneNumber,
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

        private IEnumerable<SocialLinkSettings> BuildSocialLinks()
            => [
                .. LinkedSocialLink(
                    "Mastodon",
                    MastodonHandle,
                    HandleUrl(MastodonHandle),
                    "btn btn-outline-light btn-social mx-1 icoMastodon",
                    "fa-brands fa-mastodon"),
                .. LinkedSocialLink(
                    "Pixelfed",
                    PixelfedHandle,
                    HandleUrl(PixelfedHandle),
                    "btn btn-outline-light btn-social mx-1 icoPixelfed",
                    "fa-solid fa-p"),
                .. LinkedSocialLink(
                    "LinkedIn",
                    LinkedInUsername,
                    $"https://linkedin.com/in/{LinkedInUsername}",
                    "btn btn-outline-light btn-social mx-1 icoLinkedIn",
                    "fab fa-fw fa-linkedin-in"),
                .. LinkedSocialLink(
                    "Steam",
                    SteamProfileId,
                    $"https://steamcommunity.com/profiles/{SteamProfileId}",
                    "btn btn-outline-light btn-social mx-1 icoSteam",
                    "fab fa-fw fa-steam")
            ];

        private IEnumerable<SocialLinkSettings> BuildWorkLinks()
            => [
                .. LinkedSocialLink(
                    "GitHub",
                    GitHubUsername,
                    $"https://github.com/{GitHubUsername}",
                    "btn btn-outline-light btn-social mx-1 icoGitHub",
                    "fab fa-fw fa-github"),
                .. LinkedSocialLink(
                    "DeviantArt",
                    DeviantArtUsername,
                    $"https://{DeviantArtUsername}.deviantart.com",
                    "btn btn-outline-light btn-social mx-1 icoDeviantArt",
                    "fab fa-fw fa-deviantart"),
                .. LinkedSocialLink(
                    "Steam",
                    SteamProfileId,
                    $"https://steamcommunity.com/profiles/{SteamProfileId}/myworkshopfiles",
                    "btn btn-outline-light btn-social mx-1 icoSteam",
                    "fab fa-fw fa-steam"),
                .. LinkedSocialLink(
                    "Nexus Mods",
                    NexusModsUsername,
                    $"https://next.nexusmods.com/profile/{NexusModsUsername}/mods?sortBy=downloads",
                    "btn btn-outline-light btn-social mx-1 icoNexus",
                    "fas fa-compress-arrows-alt")
            ];

        private static string HandleUrl(string handle)
        {
            if (string.IsNullOrWhiteSpace(handle))
            {
                return string.Empty;
            }

            string trimmed = handle.Trim();
            int separator = trimmed.LastIndexOf('@');

            if (separator <= 0 || separator == trimmed.Length - 1)
            {
                return string.Empty;
            }

            string username = trimmed[..separator].TrimStart('@');
            string instance = trimmed[(separator + 1)..];

            if (IsBlank(username) || IsBlank(instance))
            {
                return string.Empty;
            }

            return $"https://{instance}/@{username}";
        }

        private static bool IsBlank(string value)
            => string.IsNullOrWhiteSpace(value);

        private static IEnumerable<SocialLinkSettings> LinkedSocialLink(
            string name,
            string identifier,
            string url,
            string iconClass,
            string icon)
        {
            if (IsBlank(identifier) || IsBlank(url))
            {
                return [];
            }

            return
            [
                new SocialLinkSettings
                {
                    Name = name,
                    Url = url,
                    IconClass = iconClass,
                    Icon = icon
                }
            ];
        }
    }
}
