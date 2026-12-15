using System.Collections.Generic;

using NuciDAL.DataObjects;

namespace PersonalPresentationWebsite.DataAccess
{
    public sealed class SkillCategoryDataObject : EntityBase
    {
        public List<SkillCategoryDefinitionDataObject> Categories { get; set; } = [];
    }
}
