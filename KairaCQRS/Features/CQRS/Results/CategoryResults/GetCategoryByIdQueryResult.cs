using KairaCQRS.DataAccess.Entities;

namespace KairaCQRS.Features.CQRS.Results.CategoryResults
{
    public class GetCategoryByIdQueryResult
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ImageUrl { get; set; }

        public IList<Product> Products { get; set; }
    }
}
