using System.Collections.Generic;

using NuciDAL.DataObjects;

namespace PersonalPresentationWebsite.DataAccess
{
    public sealed class SkillCategoryDataObject : EntityBase
    {
        public Dictionary<string, SkillLevelDataObject?>? ProgrammingLanguages { get; set; }

        public Dictionary<string, SkillLevelDataObject?>? FrameworksAndTechnologies { get; set; }

        public Dictionary<string, SkillLevelDataObject?>? ToolsAndEnvironments { get; set; }

        public Dictionary<string, SkillLevelDataObject?>? CloudAndDevOps { get; set; }

        public Dictionary<string, SkillLevelDataObject?>? OtherSkills { get; set; }

        public Dictionary<string, string?>? SoftSkills { get; set; }

        public Dictionary<string, SkillLevelDataObject?>? Certifications { get; set; }

        public Dictionary<string, SkillLevelDataObject?>? OperatingSystems { get; set; }

        public Dictionary<string, SkillLevelDataObject?>? SpokenLanguages { get; set; }
    }
}
