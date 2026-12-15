using System.Collections.Generic;

using NuciDAL.DataObjects;

namespace PersonalPresentationWebsite.DataAccess
{
    public sealed class PortfolioItemDataObject : EntityBase
    {
        public int Position { get; set; }

        public string Title { get; set; } = string.Empty;

        public string ModalTitle { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string ImageAlt { get; set; } = string.Empty;

        public string ModalImageAlt { get; set; } = string.Empty;

        public List<string> Categories { get; set; } = [];

        public List<string> Description { get; set; } = [];

        public List<PortfolioFeatureDataObject> Features { get; set; } = [];

        public List<List<PortfolioLinkDataObject>> LinkGroups { get; set; } = [];

        public string? Started { get; set; }

        public string? Language { get; set; }

        public string? Technologies { get; set; }

        public string? OperatingSystems { get; set; }

        public string? Architectures { get; set; }

        public List<PortfolioDetailDataObject> Details { get; set; } = [];

        public List<PortfolioGitHubRepositoryDataObject> GithubRepositories { get; set; } = [];
    }
}
