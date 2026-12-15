using System;
using System.Collections.Generic;

using NuciDAL.Repositories;

using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.UnitTests
{
    internal sealed class InMemoryTimelineRepository : FileRepository<TimelineEventDataObject>
    {
        private readonly IReadOnlyList<TimelineEventDataObject> timelineEvents;

        public InMemoryTimelineRepository(
            IEnumerable<TimelineEventDataObject>? events)
        {
            List<TimelineEventDataObject> items = [];

            if (events is not null)
            {
                items.AddRange(events);
            }

            timelineEvents = items;
        }

        protected override IEnumerable<TimelineEventDataObject> FetchEntitiesFromFile() => timelineEvents;

        protected override void PerformFileSave()
            => throw new InvalidOperationException("The test timeline is read-only.");
    }
}
