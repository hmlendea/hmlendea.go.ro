namespace PersonalPresentationWebsite.DataAccess
{
    public sealed class PortfolioFeatureDataObject
    {
        public string Icon { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public string? LinkText { get; set; }

        public string? LinkUrl { get; set; }
    }
}
