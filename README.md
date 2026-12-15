[![Latest Release](https://img.shields.io/github/v/release/hmlendea/personal-presentation-website)](https://github.com/hmlendea/personal-presentation-website/releases/latest)
[![Website](https://img.shields.io/badge/Website-Visit-blue)](https://hmlendea.go.ro)
[![Build Status](https://github.com/hmlendea/personal-presentation-website/actions/workflows/dotnet.yml/badge.svg)](https://github.com/hmlendea/personal-presentation-website/actions/workflows/dotnet.yml)
[![License](https://img.shields.io/github/license/hmlendea/personal-presentation-website)](https://github.com/hmlendea/personal-presentation-website/blob/master/LICENSE)

# Personal Presentation Website

A configuration-driven ASP.NET Core website that presents a professional profile, a filterable portfolio of open-source projects, a skill inventory, a career chronology, and the available funding channels. Every personal detail — identity, contact and social links, portfolio items, skills, timeline events, and funding identifiers — is supplied through configuration and JSON data stores rather than hard-coded, so the same application can present any profile. Open-source figures are retrieved from the GitHub REST API through JSON endpoints that are cached on the server.

## 📑 Table of Contents

- [Capabilities](#-capabilities)
- [Use Cases](#-use-cases)
- [Usage](#-usage)
- [Known Limitations](#-known-limitations)
- [Installation](#-installation)
  - [Manual Installation](#manual-installation)
  - [Verification](#verification)
- [Configuration](#-configuration)
  - [Configuration Files](#configuration-files)
  - [Settings](#settings)
  - [Key Casing](#key-casing)
  - [Precedence](#precedence)
  - [Reload Behaviour](#reload-behaviour)
  - [Profiles and Scopes](#profiles-and-scopes)
  - [Network Ports](#network-ports)
  - [Validation](#validation)
- [Compatibility](#-compatibility)
- [Integrations](#-integrations)
- [Privacy and Data](#-privacy-and-data)
- [Development](#-development)
  - [Requirements](#requirements)
  - [Setup](#setup)
  - [Build](#build)
  - [Run](#run)
  - [Test](#test)
  - [Coverage](#coverage)
  - [Release](#release)
  - [Dependencies](#dependencies)
- [GitHub Actions](#-github-actions)
- [Project Structure](#-project-structure)
  - [Projects and Packages](#projects-and-packages)
  - [Directories](#directories)
- [Deployment](#-deployment)
- [Contributing](#-contributing)
- [Acknowledgements](#-acknowledgements)
- [Support](#-support)
- [Project Engagement](#-project-engagement)
- [License](#-license)

## ✨ Capabilities

- **Personal portfolio:** presents featured open-source projects in a filterable gallery grouped into highlights, games, mods, tools, and libraries.
- **Open-source impact figures:** displays stars earned, followers, repositories, forks, pull requests, filed issues, and commits, retrieved from GitHub.
- **Per-project metrics:** each project view shows the combined star count and the latest release tag of the repositories that make up that project.
- **Professional profile:** describes the author's background, skill inventory with proficiency popups, and career chronology.
- **Funding overview:** a dedicated page that gathers the supported channels for funding the work.
- **Discoverability:** publishes canonical links, Open Graph and Twitter metadata, `robots.txt`, and `sitemap.xml`.
- **Responsive presentation:** adapts to desktop and mobile viewports, with animated reveals while scrolling.
- **Legacy URL support:** redirects `/fund.html` to the funding page.
- **Configurable content:** the profile identity, contact and social identifiers, typewriter phrases, about and funding paragraphs, funding channels, portfolio items, skills, and timeline events are supplied through configuration and JSON data stores rather than hard-coded in the presentation code.

## 🎯 Use Cases

- **Recruiters and prospective clients:** review the professional profile, skill inventory, and career chronology in a single page.
- **Open-source users:** discover the featured projects and reach their repositories, star counts, and latest releases.
- **Supporters:** locate the available channels for funding the ongoing work.

## 🚀 Usage

Open [https://hmlendea.go.ro](https://hmlendea.go.ro) in a browser. The home page is one scrolling document organised into these sections:
- **Impact:** figures for the open-source activity since the configured GitHub registration date
- **About:** a short professional introduction
- **Portfolio:** a filterable gallery of featured projects, each opening a detailed view with star counts and the latest release tag
- **Skills:** grouped technologies, each with an experience popup
- **Timeline:** the professional chronology
- **Contact:** the available means of getting in touch

The pages are rendered on the server; client-side scripts provide the filtering, the popups, the animated reveals, and the typewriter effect on the masthead.

The user interface is fed by JSON endpoints that proxy the GitHub API:
| Endpoint | Description |
|----------|-------------|
| `/api/github/profile` | Profile of the GitHub account. |
| `/api/github/pull-requests` | Number of pull requests authored. |
| `/api/github/issues` | Number of issues authored. |
| `/api/github/commits` | Number of commits authored. |
| `/api/github/repository-totals` | Aggregate star and fork counts across all public repositories. |
| `/api/github/repos/{owner}/{repository}` | Details of one of the featured repositories listed in the portfolio data store. |
| `/api/github/repos/{owner}/{repository}/releases/latest` | Latest release of one of the featured repositories listed in the portfolio data store. |

## ⚠️ Known Limitations

- GitHub figures are fetched through the public GitHub API and cached on the server for at least 30 minutes, so they can lag behind GitHub.
- The interface depends on third-party content delivery networks for Bootstrap, Font Awesome, jQuery, Animate.css, and Google Fonts; if those are unreachable, the presentation degrades.
- Project cover images are loaded directly from the default branch of the respective repository on GitHub.

## 📦 Installation

[![Obtain it from GitHub](https://raw.githubusercontent.com/hmlendea/readme-assets/master/badges/stores/github.png)](https://github.com/hmlendea/personal-presentation-website/releases)

### Manual Installation

Download the archive that matches the target platform from [GitHub Releases](https://github.com/hmlendea/personal-presentation-website/releases), extract it, and launch the `PersonalPresentationWebsite` executable (`.exe` on Windows).

The archives are self-contained builds, so no separate .NET runtime installation is required, and the application reports the URL it listens on once it has started.

The data files under `PersonalPresentationWebsite/Data/` are excluded from version control and removed from the published output, so supply `portfolio.json`, `skills.json`, and `timeline.json` at the configured `dataStore` paths (by default, a `Data` directory beside the executable / content root) before starting the application.

### Verification

After the application has started, the console reports the addresses it is listening on, and opening one of those addresses in a browser renders the home page.

## ⚙️ Configuration

### Configuration Files

| File | Scope | Purpose |
|------|-------|---------|
| `PersonalPresentationWebsite/appsettings.json` | Application | Defines the data store path, the profile identity, contact details, and social identifiers, the GitHub cache duration, the funding identifiers, the log levels, and the accepted host headers. |

### Settings

The subsequent settings are recognised:
| Section | Key | Type | Default | Required | Description |
|---------|-----|------|---------|----------|-------------|
| `dataStore` | `portfolioPath` | `string` | `Data/portfolio.json` | Yes | Path of the JSON data store holding the portfolio items. A relative path is resolved against the content root; an absolute path is used as configured. |
| `dataStore` | `skillsPath` | `string` | `Data/skills.json` | Yes | Path of the JSON data store holding the skills values. A relative path is resolved against the content root; an absolute path is used as configured. The JSON supplies each category's key, icon, and title and each skill's name, popup name, description, level, or soft-skill value. A skill with no popup value or description and level text is omitted from the interface, and a category with no remaining skills is omitted as well. |
| `dataStore` | `timelinePath` | `string` | `Data/timeline.json` | Yes | Path of the JSON data store holding the timeline events. A relative path is resolved against the content root; an absolute path is used as configured. Each event supplies its title, date, description, and type. The date must be in `YYYY-MM-DD` format; a date of 1 January is displayed as the year alone. Events are displayed in descending date order (most recent first), alternating sides, keeping their file order among events sharing a date. The type selects a predefined badge and icon combination: `work`, `education`, `certification`, and `award`; an unknown type falls back to the `education` combination, and a date that is not in `YYYY-MM-DD` format causes the application to throw `FormatException` while rendering. |
| `profile` | `name` | `string` | `""` | No | Display name shown in the page title, navigation brand, masthead heading, meta author tags, and copyright line. |
| `profile` | `siteUrl` | `string` | `""` | No | Base URL of the site, without a trailing slash; used for the Open Graph and Twitter URL tags and to generate the `sitemap.xml` and `robots.txt` responses. |
| `profile` | `avatarUrl` | `string` | `""` | No | Avatar image shown in the masthead, used as the favicon, and referenced by the Open Graph and Twitter image tags. |
| `profile` | `description` | `string` | `""` | No | Short professional description used for the Open Graph and Twitter description tags. |
| `profile` | `typewriterPhrases` | `string[]` | `[]` | No | Phrases cycled by the typewriter effect in the masthead; no phrase is shown when the list is empty. |
| `profile` | `aboutParagraphs` | `string[]` | `[]` | No | Paragraphs of the About section, split across the two layout columns; nothing is rendered when the list is empty. |
| `profile` | `emailAddress` | `string` | `""` | No | Contact e-mail address; the e-mail contact row is skipped when empty. The link address is derived from it. |
| `profile` | `phoneNumber` | `string` | `""` | No | Phone contact value, for example a Signal handle; the phone contact row is skipped when empty. |
| `profile` | `phoneUrl` | `string` | `""` | No | Phone contact link address, for example a Signal profile URL. |
| `profile` | `locationLabel` | `string` | `""` | No | Location contact label; the location contact row is skipped when empty. |
| `profile` | `locationUrl` | `string` | `""` | No | Location contact link address, for example a maps URL. |
| `profile` | `mastodonHandle` | `string` | `""` | No | Mastodon handle in the form `@username@instance`; the profile address is derived from it for the identity link tag and the footer social link, and the link is skipped when empty or malformed. |
| `profile` | `pixelfedHandle` | `string` | `""` | No | Pixelfed handle in the form `@username@instance`; the footer social link is derived from it and skipped when empty or malformed. |
| `profile` | `linkedInUsername` | `string` | `""` | No | LinkedIn public-profile identifier; the footer social link is derived from it and skipped when empty. |
| `profile` | `steamProfileId` | `string` | `""` | No | Steam numeric profile identifier used for both the footer social link and the footer and funding-page workshop links; the links are derived from it and skipped when empty. |
| `profile` | `nexusModsUsername` | `string` | `""` | No | Nexus Mods profile name used for the footer work link and the funding-page navigation link; the links are derived from it and skipped when empty. |
| `profile` | `gitHubUsername` | `string` | `""` | No | GitHub account name; the footer work link, the impact-stat links, the source link, and the funding-page navigation link are derived from it. |
| `profile` | `gitHubSourceRepository` | `string` | `""` | No | Name of the repository holding this website's source; the `(Source)` link in the footer is derived as `https://github.com/{gitHubUsername}/{gitHubSourceRepository}` and is empty when unset. |
| `profile` | `deviantArtUsername` | `string` | `""` | No | DeviantArt account name; the footer work link and the funding-page navigation link are derived from it and skipped when empty. |
| `gitHub` | `cacheDurationInMinutes` | `integer` | `30` | No | Number of minutes for which GitHub API responses are cached. |
| `gitHub` | `registrationDate` | `string` | `""` | No | GitHub registration date in `YYYY-MM-DD` format; shown as `Since {Month YYYY}` above the impact figures, and the caption is omitted when the value is empty or not in that format. |
| `funding` | `introParagraphs` | `string[]` | `[]` | No | Introductory paragraphs of the funding page, split across the two layout columns; nothing is rendered when the list is empty. |
| `funding` | `patreonUsername` | `string` | `""` | No | Patreon account name; the channel is skipped when empty. |
| `funding` | `revolutUsername` | `string` | `""` | No | Revolut account name; the channel is skipped when empty. |
| `funding` | `payPalHostedButtonId` | `string` | `""` | No | PayPal hosted button identifier; the channel is skipped when empty. |
| `funding` | `gitHubSponsorsUsername` | `string` | `""` | No | GitHub account name for sponsorships; the channel is skipped when empty. |
| `funding` | `liberaPayUsername` | `string` | `""` | No | LiberaPay account name; the channel is skipped when empty. |
| `funding` | `buyMeACoffeeUsername` | `string` | `""` | No | Buy Me a Coffee account name; the channel is skipped when empty. |
| `funding` | `kofiUsername` | `string` | `""` | No | Ko-fi account name; the channel is skipped when empty. |
| `funding:saltBank` | `iban` | `string` | `""` | No | IBAN of the Salt Bank account; the channel is skipped when empty. |
| `funding:saltBank` | `swift` | `string` | `""` | No | SWIFT or BIC code of the Salt Bank account. |
| `logging:logLevel` | `default` | `string` | `Information` | No | Minimum log level for all categories. |
| `logging:logLevel` | `Microsoft.AspNetCore` | `string` | `Warning` | No | Minimum log level for the ASP.NET Core categories. |
| — | `allowedHosts` | `string` | `*` | No | Semicolon-separated list of accepted `Host` header values. |

### Key Casing

Configuration keys are case-insensitive, so `patreonUsername`, `PatreonUsername`, and `PATREONUSERNAME` all bind to the same setting, and the same applies to every section and key.

### Precedence

Configuration is resolved through the standard ASP.NET Core providers. From highest to lowest precedence:
- Command-line arguments
- Environment variables
- `appsettings.{Environment}.json`
- `appsettings.json`

### Reload Behaviour

`dataStore:portfolioPath`, `dataStore:skillsPath`, `dataStore:timelinePath`, `gitHub:cacheDurationInMinutes`, `gitHub:registrationDate`, the `profile` values (including `typewriterPhrases` and `aboutParagraphs`), and the `funding` values (including `introParagraphs`) are read once while starting, so a change requires restarting the application; the JSON data stores are likewise loaded into singleton repositories at start-up. The cache duration additionally determines the expiry of the output cache.

### Profiles and Scopes

Local development relies on the launch profiles declared in `PersonalPresentationWebsite/Properties/launchSettings.json`:
| Profile | Environment | URLs |
|---------|-------------|------|
| `http` | `Development` | `http://localhost:5296` |
| `https` | `Development` | `https://localhost:7198` and `http://localhost:5296` |

Outside the development environment the application registers the exception handler, the HTTP Strict Transport Security middleware, and the HTTPS redirection.

### Network Ports

| Port | Protocol | Direction | Purpose | Required |
|------|----------|-----------|---------|----------|
| `5296` | HTTP | Inbound | Local development through the `http` launch profile. | No |
| `7198` | HTTPS | Inbound | Local development through the `https` launch profile. | No |

### Validation

A value below `30` for `gitHub:cacheDurationInMinutes` causes the application to throw `ArgumentOutOfRangeException` while starting, so the process refuses to run until the value is corrected.

An empty or blank `dataStore:portfolioPath`, `dataStore:skillsPath`, or `dataStore:timelinePath` causes the application to throw `ArgumentException` while starting, so the process refuses to run until the path is corrected.

A funding channel is rendered only when its identifier is present, so clearing or omitting an identifier removes that channel from the page. A contact row is likewise rendered only when its value is present, so clearing or omitting `profile:emailAddress`, `profile:phoneNumber`, or `profile:locationLabel` removes that row from the contact section. A social or work link is likewise rendered only when its identifier is present, so clearing or omitting a `profile` social identifier removes that link from the footer. A bank transfer channel is likewise rendered only when its `Iban` is present, so additional banks can be added without displaying incomplete accounts.

## 🧩 Compatibility

| Component | Supported Versions | Notes |
|-----------|--------------------|-------|
| Linux | `linux-x64`, `linux-arm`, `linux-arm64` | Self-contained release archives. |
| macOS | `osx-x64`, `osx-arm64` | Self-contained release archives. |
| Windows | `win-x64`, `win-arm64` | Self-contained release archives. |
| Browsers | Any current browser with JavaScript enabled | JavaScript powers the portfolio filtering, the skill popups, the typewriter effect, and the scroll animations. |

## 🔌 Integrations

| Integration | Compatibility | Purpose | Required |
|-------------|---------------|---------|----------|
| [GitHub REST API](https://docs.github.com/rest) | `api.github.com`, media type `application/vnd.github+json` | Supplies the profile statistics, the repository details, and the latest release tags shown in the impact and portfolio sections. | Yes |

## 🛡️ Privacy and Data

The website sets no cookies, runs no analytics, and persists no information concerning its visitors.

The public GitHub figures shown in the interface are retrieved server-side and held in a memory cache in order to limit the load on the GitHub API. The pages additionally load assets from third-party services, so the browser contacts jsDelivr, cdnjs, Google Fonts, and GitHub directly for stylesheets, scripts, typefaces, and images.

| Data | Purpose | Storage | Retention | Optional |
|------|---------|---------|-----------|----------|
| Public GitHub account and repository statistics | Render the open-source impact and portfolio figures | Server memory | At least 30 minutes after each retrieval | No |

## 🛠️ Development

### Requirements

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Setup

```bash
git clone https://github.com/hmlendea/personal-presentation-website.git
cd personal-presentation-website
dotnet restore PersonalPresentationWebsite/PersonalPresentationWebsite.csproj
```

### Build

```bash
dotnet build PersonalPresentationWebsite/PersonalPresentationWebsite.csproj
```

The equivalent `build`, `publish`, and `watch` tasks are defined in `.vscode/tasks.json`.

### Run

```bash
dotnet run --project PersonalPresentationWebsite/PersonalPresentationWebsite.csproj
```

The `http` launch profile applies by default, so the site becomes available at `http://localhost:5296`. For an automatic restart after every change:

```bash
dotnet watch run --project PersonalPresentationWebsite/PersonalPresentationWebsite.csproj
```

### Test

The NUnit unit suite renders the Razor pages with bUnit, while the integration suite hosts the application with `WebApplicationFactory` and replaces the GitHub `HttpClient` with a stub handler, so no live GitHub access is required:

```bash
dotnet test PersonalPresentationWebsite.slnx
```

### Coverage

Generate a Cobertura report with Coverlet:

```bash
dotnet test PersonalPresentationWebsite.slnx --collect:"XPlat Code Coverage" --results-directory TestResults
```

### Release

Publish a GitHub release with a semantic-version tag (for example `v2.0.0`); the `GitHub Release` workflow (`.github/workflows/github-release.yml`) then builds the release artefacts and attaches them to the release.

The workflow derives the .NET version from `PersonalPresentationWebsite/PersonalPresentationWebsite.csproj` and validates that the tag is a semantic version. For each supported runtime identifier (`linux-arm`, `linux-arm64`, `linux-x64`, `osx-arm64`, `osx-x64`, `win-arm64`, `win-x64`) it publishes a self-contained release build with the version, assembly version, file version, and informational version set from the tag, removes gitignored data files and debug symbols, and packages the output as a `.zip` archive (or copies a lone binary, renamed to `personal-presentation-website_<version>_<runtime>`).

### Dependencies

| Package | Version | Scope | Purpose |
|---------|---------|-------|---------|
| `NuciDAL` | 4.3.2 | Runtime | Provides the JSON file repositories that load the portfolio, skills, and timeline data stores. |
| `NuciWeb.HTTP` | 1.7.3 | Runtime | Provides the HTTP client factory used to query the GitHub REST API. |
| `Bootstrap` | 5.3.3 | Runtime (front end) | Layout, components, and utility styles. |
| `Start Bootstrap Freelancer` | 7.0.7 | Runtime (front end) | Base theme of the presentation layout. |
| `Font Awesome` | 6.7.2 | Runtime (front end) | Iconography. |
| `jQuery` | 3.7.1 | Runtime (front end) | Client-side helper library. |
| `jQuery Easing` | 1.12.1 | Runtime (front end) | Easing functions for the scroll animations. |
| `Animate.css` | 4.1.1 | Runtime (front end) | Entry animations. |
| `WOW.js` | 1.1.2 | Runtime (front end) | Reveals animated elements while scrolling. |
| `bunit` | 2.15.2 | Development | Renders the Razor components in the unit tests. |
| `coverlet.collector` | 10.1.0 | Development | Coverage collection during test execution. |
| `Microsoft.CodeAnalysis.CSharp` | 5.0.0 | Development | Roslyn source and semantic analysis for the architecture tests. |
| `Microsoft.AspNetCore.Mvc.Testing` | 10.0.14 | Development | Hosts the application for the integration tests. |
| `Microsoft.NET.Test.Sdk` | 18.11.0 | Development | Test runner infrastructure. |
| `NUnit` | 5.0.0 | Development | Unit testing framework. |
| `NUnit.Analyzers` | 4.15.0 | Development | NUnit assertion and API analysers. |
| `NUnit3TestAdapter` | 6.3.1 | Development | VS Test Platform adapter. |
| `TngTech.ArchUnitNET` | 0.13.5 | Development | Architecture and convention rules for the architecture tests. |
| `TngTech.ArchUnitNET.NUnit` | 0.13.5 | Development | NUnit integration for the architecture tests. |

## ⚙️ GitHub Actions

The repository uses the following workflows:

| Workflow | Trigger | Purpose |
|----------|---------|---------|
| [`.github/workflows/dotnet.yml`](.github/workflows/dotnet.yml) | Push or pull request to `master` | Restores, builds, and tests the .NET 10.0 project. |
| [`.github/workflows/github-release.yml`](.github/workflows/github-release.yml) | Published release | Builds the self-contained release artefacts for all supported platforms and attaches them to the release. |

The `.NET` workflow runs on `ubuntu-latest`, installs the .NET 10.0 SDK, restores NuGet packages, builds the solution, and executes the unit and integration test projects. The `GitHub Release` workflow runs on `ubuntu-latest` with a matrix over all supported runtime identifiers, derives the .NET version from `PersonalPresentationWebsite/PersonalPresentationWebsite.csproj`, publishes each self-contained release artefact, and publishes it with `softprops/action-gh-release`.

## 🗂️ Project Structure

The repository hosts the ASP.NET Core project, its unit and integration test projects, alongside the solution file and the editor configuration.

### Projects and Packages

| Project | Type | Purpose |
|---------|------|---------|
| `PersonalPresentationWebsite/` | ASP.NET Core web application | Renders and serves the website. |
| `PersonalPresentationWebsite.UnitTests/` | NUnit test project | Verifies the rendered pages and components with bUnit. |
| `PersonalPresentationWebsite.IntegrationTests/` | NUnit test project | Verifies the HTTP endpoints and the startup configuration against a stubbed GitHub API. |
| `PersonalPresentationWebsite.ArchitectureTests/` | NUnit test project | Enforces dependency, source-convention, documentation, and repository-hygiene rules with ArchUnitNET and Roslyn inspections. |

### Directories

| Directory | Purpose |
|-----------|---------|
| `PersonalPresentationWebsite/` | The ASP.NET Core project that renders and serves the website. |
| `PersonalPresentationWebsite/Components/` | Razor components, where `App.razor` is the HTML document, `Routes.razor` the router, and `Pages/` the individual pages. |
| `PersonalPresentationWebsite/Configuration/` | Settings classes bound to the `dataStore`, `profile`, `gitHub`, and `funding` sections, including the derived contact, social, work, and funding links. |
| `PersonalPresentationWebsite/DataAccess/` | Data objects stored in the JSON data stores: portfolio items, skill categories, and timeline events. |
| `PersonalPresentationWebsite/Presentation/` | Pure formatting helpers for the profile, portfolio, skills, timeline, and sitemap output. |
| `PersonalPresentationWebsite/Endpoints/` | Minimal API endpoints that proxy the GitHub REST API and generate `sitemap.xml` and `robots.txt` from the configured site URL. |
| `PersonalPresentationWebsite/Properties/` | Launch profiles used during local development. |
| `PersonalPresentationWebsite/wwwroot/` | Static assets: stylesheets, scripts, and images. |
| `PersonalPresentationWebsite/wwwroot/assets/img/funding/` | Logos of the supported funding platforms. |
| `PersonalPresentationWebsite/wwwroot/css/` | Custom stylesheets layered on top of the theme. |
| `PersonalPresentationWebsite/wwwroot/js/` | Progressive-enhancement scripts for filtering, popups, typewriter, and animation. |
| `PersonalPresentationWebsite.UnitTests/` | bUnit tests covering the rendered pages, layout, and error component. |
| `PersonalPresentationWebsite.IntegrationTests/` | Endpoint and startup tests hosting the application in memory. |
| `PersonalPresentationWebsite.ArchitectureTests/` | Dependency, convention, documentation, and hygiene fitness tests over the production sources and repository files. |
| `.vscode/` | Editor tasks and launch configuration for building, publishing, and running the site. |

## 🚢 Deployment

The website is served at [https://hmlendea.go.ro](https://hmlendea.go.ro). Every release attaches self-contained archives for the supported platforms, and the deployed instance runs the published output of the matching archive.

The application redirects HTTP requests to HTTPS and, outside the development environment, emits HTTP Strict Transport Security headers, so the host must terminate TLS.

## 🤝 Contributing

You are welcome to submit any suggestion, feedback, or modification to this project.

When doing so, please:
- Maintain cross-platform compatibility
- Submit focused pull requests that conform to the existing code style
- Maintain your branch synchronised with `master`
- Revise the documentation when functionality changes
- Properly test all modifications, including edge cases and error conditions
- Include tests for additional or modified functionality
- Raise a new [issue](https://github.com/hmlendea/personal-presentation-website/issues) for problems or suggestions

## 🙏 Acknowledgements

- [Bootstrap](https://getbootstrap.com/): layout, components, and utility styles.
- [Start Bootstrap Freelancer](https://startbootstrap.com/theme/freelancer): the theme the presentation layout derives from.
- [Font Awesome](https://fontawesome.com/): iconography.
- [jQuery](https://jquery.com/) and [jQuery Easing](https://github.com/gdsmith/jquery.easing): client-side helpers used by the scripts.
- [Animate.css](https://animate.style/) and [WOW.js](https://wowjs.uk/): entry and scroll animations.
- [Google Fonts](https://fonts.google.com/): the Montserrat and Lato typefaces.

## 💬 Support

For support, please [open an issue](https://github.com/hmlendea/personal-presentation-website/issues).

## 💝 Project Engagement

Discovered a problem with Personal Presentation Website or have a suggestion for it? [Open an issue](https://github.com/hmlendea/personal-presentation-website/issues)!

If you find this project useful, consider starring ⭐️ it on GitHub!

## 📄 License

This project is being distributed under the `GNU General Public License v3.0` or later.
See [LICENSE](./LICENSE) for additional information.
