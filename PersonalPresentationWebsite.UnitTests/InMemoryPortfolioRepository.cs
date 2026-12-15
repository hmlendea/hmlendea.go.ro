using System;
using System.Collections.Generic;

using NuciDAL.Repositories;

using PersonalPresentationWebsite.DataAccess;

namespace PersonalPresentationWebsite.UnitTests
{
    internal sealed class InMemoryPortfolioRepository : FileRepository<PortfolioItemDataObject>
    {
        private static readonly int portfolioItemCount = 16;

        private readonly IReadOnlyList<PortfolioItemDataObject> portfolioItems;

        public InMemoryPortfolioRepository()
        {
            List<PortfolioItemDataObject> items = [];

            for (int position = 0; position < portfolioItemCount; position += 1)
            {
                items.Add(new PortfolioItemDataObject
                {
                    Id = $"portfolioModalDescription{position}",
                    Position = position,
                    Title = $"Project {position}",
                    ModalTitle = $"Project {position}",
                    ImageUrl = "https://example.com/portfolio.png",
                    ImageAlt = $"Project {position}",
                    ModalImageAlt = $"Project {position}",
                    Categories = ["highlights"]
                });
            }

            portfolioItems = items;
        }

        protected override IEnumerable<PortfolioItemDataObject> FetchEntitiesFromFile() => portfolioItems;

        protected override void PerformFileSave()
            => throw new InvalidOperationException("The test portfolio is read-only.");
    }
}
