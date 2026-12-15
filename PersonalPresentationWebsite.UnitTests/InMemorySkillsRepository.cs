using System;
using System.Collections.Generic;

using NuciDAL.Repositories;

using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.UnitTests
{
    internal sealed class InMemorySkillsRepository : FileRepository<SkillCategoryDataObject>
    {
        private readonly IReadOnlyList<SkillCategoryDataObject> skillData;

        public InMemorySkillsRepository(
            SkillCategoryDataObject? data)
        {
            List<SkillCategoryDataObject> items = [];

            if (data is not null)
            {
                items.Add(data);
            }

            skillData = items;
        }

        protected override IEnumerable<SkillCategoryDataObject> FetchEntitiesFromFile() => skillData;

        protected override void PerformFileSave()
            => throw new InvalidOperationException("The test skills data is read-only.");
    }
}
