using System.Collections.Generic;

namespace PersonalPresentationWebsite.Presentation
{
    public sealed class SkillCategoryDefinition(
        string key,
        string icon,
        string title,
        IEnumerable<SkillDefinition> skills)
    {
        public string Key { get; } = key;

        public string Icon { get; } = icon;

        public string Title { get; } = title;

        public IEnumerable<SkillDefinition> Skills { get; } = skills;
    }
}
