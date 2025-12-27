using KairaCQRS.Features.CQRS.Results.CategoryResults;

namespace KairaCQRS.Features.Mediator.Results
{
    public class GetProductByIdQueryResult
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public GetCategoryQueryResult Category { get; set; }
    }
}
