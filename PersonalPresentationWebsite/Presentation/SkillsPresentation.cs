using System.Collections.Generic;

using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.Presentation
{
    public static class SkillsPresentation
    {
        private static int MaximumLevel => 5;

        public static IEnumerable<SkillDataObject> VisibleSkills(
            SkillCategoryDefinitionDataObject category)
        {
            List<SkillDataObject> visibleSkills = [];

            foreach (SkillDataObject skill in category.Skills)
            {
                if (!SkillsPresentation.HasSkillValue(skill))
                {
                    continue;
                }

                visibleSkills.Add(skill);
            }

            return visibleSkills;
        }

        public static bool HasSkillValue(SkillDataObject skill)
        {
            if (skill.PopupName is null)
            {
                return !string.IsNullOrWhiteSpace(skill.Value);
            }

            return skill.Level is not null || skill.Description is not null || skill.LevelText is not null;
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
    }
}
