using NuciDAL.DataObjects;

namespace PersonalPresentationWebsite.DataAccess
{
    public sealed class TimelineEventDataObject : EntityBase
    {
        public string Title { get; set; } = string.Empty;

        public string Date { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;
    }
}
