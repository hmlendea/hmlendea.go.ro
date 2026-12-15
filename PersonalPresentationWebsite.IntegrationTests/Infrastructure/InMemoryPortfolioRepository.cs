using System;
using System.Collections.Generic;
using System.Linq;

using NuciDAL.Repositories;

using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.IntegrationTests.Infrastructure
{
    internal sealed class InMemoryPortfolioRepository : FileRepository<PortfolioItemDataObject>
    {
        private readonly IReadOnlyList<PortfolioItemDataObject> portfolioItems;

        internal InMemoryPortfolioRepository()
        {
            portfolioItems =
            [
                new PortfolioItemDataObject
                {
                    Id = "test-portfolio-item",
                    GithubRepositories =
                    [
                        new PortfolioGitHubRepositoryDataObject
                        {
                            Repository = $"{TestGitHubIdentity.Username}/{TestGitHubIdentity.Repository}"
                        }
                    ]
                }
            ];
        }

        protected override IEnumerable<PortfolioItemDataObject> FetchEntitiesFromFile()
            => portfolioItems.ToList();

        protected override void PerformFileSave()
            => throw new InvalidOperationException("The test portfolio repository is read-only.");
    }
}
