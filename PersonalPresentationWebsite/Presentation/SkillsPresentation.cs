using System.Collections.Generic;

using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.Presentation
{
    public static class SkillsPresentation
    {
        public static IEnumerable<SkillCategoryDefinition> Categories { get; } =
        [
            new SkillCategoryDefinition(
                "programmingLanguages",
                "code",
                "Programming Languages",
            [
                new SkillDefinition("cSharp", "C#", "C#"),
                new SkillDefinition("bash", "Bash", "Bash"),
                new SkillDefinition("sql", "SQL", "SQL"),
                new SkillDefinition("python", "Python", "Python"),
                new SkillDefinition("typeScript", "TypeScript", "TypeScript"),
                new SkillDefinition("javaScript", "JavaScript", "JavaScript"),
                new SkillDefinition("powerShell", "PowerShell", "PowerShell"),
            ]),
            new SkillCategoryDefinition(
                "frameworksAndTechnologies",
                "layer-group",
                "Frameworks & Technologies",
            [
                new SkillDefinition("dotNetCore", ".NET Core", ".NET Core"),
                new SkillDefinition("dotNetFramework", ".NET Framework", ".NET Framework"),
                new SkillDefinition("aspNetCore", "ASP.NET Core", "ASP.NET Core"),
                new SkillDefinition("aspNetWebApi", "ASP.NET Web API", "ASP.NET Web API"),
                new SkillDefinition(
                    "microservicesArchitecture",
                    "Microservices Architecture",
                    "Microservices Architecture"),
                new SkillDefinition("designPatterns", "Design Patterns", "Design Patterns"),
                new SkillDefinition("linq", "LINQ", "LINQ"),
                new SkillDefinition("monoGameXna", "MonoGame / XNA", "MonoGame / XNA"),
                new SkillDefinition("electron", "Electron", "Electron"),
                new SkillDefinition("winForms", "WinForms", "WinForms"),
                new SkillDefinition("gtkSharp", "GTK#", "GTK#"),
                new SkillDefinition("razor", "Razor", "Razor"),
            ]),
            new SkillCategoryDefinition(
                "toolsAndEnvironments",
                "screwdriver-wrench",
                "Tools & Environments",
            [
                new SkillDefinition("git", "Git", "Git"),
                new SkillDefinition("github", "GitHub", "GitHub"),
                new SkillDefinition("visualStudio", "Visual Studio", "Visual Studio"),
                new SkillDefinition(
                    "visualStudioCode",
                    "Visual Studio Code",
                    "Visual Studio Code"),
                new SkillDefinition("cli", "CLI", "CLI"),
                new SkillDefinition("gitHubCopilot", "GitHub Copilot", "GitHub Copilot"),
                new SkillDefinition("postman", "Postman", "Postman"),
                new SkillDefinition("swaggerOpenApi", "Swagger / OpenAPI", "Swagger / OpenAPI"),
                new SkillDefinition("nunit", "NUnit", "NUnit"),
                new SkillDefinition("nuget", "NuGet", "NuGet"),
                new SkillDefinition("bruno", "Bruno", "Bruno"),
                new SkillDefinition(
                    "microsoftSqlServer",
                    "Microsoft SQL Server",
                    "Microsoft SQL Server"),
                new SkillDefinition("gimp", "GIMP", "GIMP"),
                new SkillDefinition("inkscape", "Inkscape", "Inkscape"),
            ]),
            new SkillCategoryDefinition(
                "cloudAndDevOps",
                "cloud",
                "Cloud & DevOps",
            [
                new SkillDefinition("sonarQube", "SonarQube", "SonarQube"),
                new SkillDefinition(
                    "awsCloudFormation",
                    "AWS CloudFormation",
                    "AWS CloudFormation"),
                new SkillDefinition("gitHubActions", "GitHub Actions", "GitHub Actions"),
                new SkillDefinition("aws", "AWS", "AWS"),
                new SkillDefinition("amazonS3", "Amazon S3", "Amazon S3"),
                new SkillDefinition("awsLambda", "AWS Lambda", "AWS Lambda"),
                new SkillDefinition("amazonSqs", "Amazon SQS", "Amazon SQS"),
                new SkillDefinition("amazonDynamoDb", "Amazon DynamoDB", "Amazon DynamoDB"),
                new SkillDefinition(
                    "amazonCloudWatch",
                    "Amazon CloudWatch",
                    "Amazon CloudWatch"),
                new SkillDefinition("kubernetes", "Kubernetes", "Kubernetes"),
                new SkillDefinition("jenkins", "Jenkins", "Jenkins"),
                new SkillDefinition("cloudBees", "CloudBees", "CloudBees"),
                new SkillDefinition("selenium", "Selenium", "Selenium"),
                new SkillDefinition("playwright", "Playwright", "Playwright"),
                new SkillDefinition("flatpakSnap", "Flatpak / Snap", "Flatpak / Snap"),
                new SkillDefinition("splunk", "Splunk", "Splunk"),
                new SkillDefinition("sysdig", "Sysdig", "Sysdig"),
                new SkillDefinition("snyk", "Snyk", "Snyk"),
                new SkillDefinition(
                    "awsSecretsManager",
                    "AWS Secrets Manager",
                    "AWS Secrets Manager"),
                new SkillDefinition("awsIam", "AWS IAM", "AWS IAM"),
            ]),
            new SkillCategoryDefinition(
                "otherSkills",
                "star",
                "Other Skills",
            [
                new SkillDefinition("oop", "OOP", "OOP"),
                new SkillDefinition("restApis", "REST APIs", "REST APIs"),
                new SkillDefinition("agileScrum", "Agile / Scrum", "Agile / Scrum"),
                new SkillDefinition("openSource", "Open-Source", "Open-Source"),
                new SkillDefinition(
                    "iotRaspberryPi",
                    "IoT / Raspberry Pi",
                    "IoT / Raspberry Pi"),
                new SkillDefinition("selfHosting", "Self-Hosting", "Self-Hosting"),
                new SkillDefinition("homeAutomation", "Home Automation", "Home Automation"),
                new SkillDefinition("onlinePrivacy", "Online Privacy", "Online Privacy"),
                new SkillDefinition(
                    "penetrationTesting",
                    "Penetration Testing",
                    "Penetration Testing"),
            ]),
            new SkillCategoryDefinition(
                "softSkills",
                "people-group",
                "Soft Skills",
            [
                new SkillDefinition("reliability", "Reliability", null),
                new SkillDefinition("criticalThinking", "Critical Thinking", null),
                new SkillDefinition("continuousLearning", "Continuous Learning", null),
                new SkillDefinition("attentionToDetail", "Attention to Detail", null),
                new SkillDefinition("collaborationTeamwork", "Collaboration & Teamwork", null),
                new SkillDefinition("openMinded", "Open-Minded", null),
            ]),
            new SkillCategoryDefinition(
                "certifications",
                "certificate",
                "Certifications",
            [
                new SkillDefinition(
                    "microsoftMcsd70483",
                    "Microsoft MCSD 70-483",
                    "Microsoft MCSD 70-483"),
                new SkillDefinition(
                    "safe4Practitioner",
                    "SAFe® 4 Practitioner",
                    "SAFe® 4 Practitioner"),
                new SkillDefinition(
                    "ciscoNetworkAcademy",
                    "CISCO Network Academy",
                    "CISCO Network Academy"),
            ]),
            new SkillCategoryDefinition(
                "operatingSystems",
                "desktop",
                "Operating Systems",
            [
                new SkillDefinition("linux", "Linux", "Linux"),
                new SkillDefinition("windows", "Windows", "Windows"),
            ]),
            new SkillCategoryDefinition(
                "spokenLanguages",
                "language",
                "Spoken Languages",
            [
                new SkillDefinition("romanian", "Romanian", "🇷🇴 Romanian"),
                new SkillDefinition("english", "English", "🇬🇧 English"),
                new SkillDefinition("spanish", "Spanish", "🇪🇸 Spanish"),
            ]),
        ];

        private static int MaximumLevel => 5;

        public static IEnumerable<SkillDefinition> VisibleSkills(
            SkillCategoryDefinition category,
            SkillCategoryDataObject? data)
        {
            List<SkillDefinition> visible = [];

            if (data is null)
            {
                return visible;
            }

            foreach (SkillDefinition skill in category.Skills)
            {
                if (!HasSkillValue(category.Key, skill.Key, data))
                {
                    continue;
                }

                visible.Add(skill);
            }

            return visible;
        }

        public static SkillLevelDataObject? LevelFor(
            SkillCategoryDefinition category,
            string skillKey,
            SkillCategoryDataObject? data)
        {
            if (data is null)
            {
                return null;
            }

            Dictionary<string, SkillLevelDataObject?>? values = category.Key switch
            {
                "programmingLanguages" => data.ProgrammingLanguages,
                "frameworksAndTechnologies" => data.FrameworksAndTechnologies,
                "toolsAndEnvironments" => data.ToolsAndEnvironments,
                "cloudAndDevOps" => data.CloudAndDevOps,
                "otherSkills" => data.OtherSkills,
                "certifications" => data.Certifications,
                "operatingSystems" => data.OperatingSystems,
                "spokenLanguages" => data.SpokenLanguages,
                _ => null
            };

            if (values is null)
            {
                return null;
            }

            if (values.TryGetValue(skillKey, out SkillLevelDataObject? value))
            {
                return value;
            }

            return null;
        }

        public static string? SoftSkillText(
            string skillKey,
            SkillCategoryDataObject? data)
        {
            if (data?.SoftSkills is null)
            {
                return null;
            }

            if (data.SoftSkills.TryGetValue(skillKey, out string? value))
            {
                return value;
            }

            return null;
        }

        public static string LevelText(
            int? level,
            string? levelText)
        {
            string stars = string.Empty;

            if (level is not null)
            {
                int filled = level.Value;

                if (filled < 0)
                {
                    filled = 0;
                }

                if (filled > MaximumLevel)
                {
                    filled = MaximumLevel;
                }

                stars = new string('★', filled) + new string('☆', MaximumLevel - filled);
            }

            if (string.IsNullOrWhiteSpace(stars))
            {
                if (levelText is null)
                {
                    return string.Empty;
                }

                return levelText;
            }

            if (string.IsNullOrWhiteSpace(levelText))
            {
                return stars;
            }

            return stars + "\u2002" + levelText;
        }

        private static bool HasSkillValue(
            string categoryKey,
            string skillKey,
            SkillCategoryDataObject data)
        {
            if (categoryKey == "softSkills")
            {
                string? value = SoftSkillText(skillKey, data);

                return !string.IsNullOrWhiteSpace(value);
            }

            Dictionary<string, SkillLevelDataObject?>? values = categoryKey switch
            {
                "programmingLanguages" => data.ProgrammingLanguages,
                "frameworksAndTechnologies" => data.FrameworksAndTechnologies,
                "toolsAndEnvironments" => data.ToolsAndEnvironments,
                "cloudAndDevOps" => data.CloudAndDevOps,
                "otherSkills" => data.OtherSkills,
                "certifications" => data.Certifications,
                "operatingSystems" => data.OperatingSystems,
                "spokenLanguages" => data.SpokenLanguages,
                _ => null
            };

            if (values is null)
            {
                return false;
            }

            if (!values.TryGetValue(skillKey, out SkillLevelDataObject? level))
            {
                return false;
            }

            return level is not null;
        }
    }
}
