using System.Collections.Generic;

namespace PersonalPresentationWebsite.DataAccess
{
    public sealed class SkillCategoryDefinitionDataObject
    {
        public string Key { get; set; } = string.Empty;

        public string Icon { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public List<SkillDataObject> Skills { get; set; } = [];
    }
}
