using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Dispatchers;
using KairaCQRS.Features.CQRS.Queries;
using KairaCQRS.Features.CQRS.Results.CategoryResults;
using KairaCQRS.Repositories;

namespace KairaCQRS.Features.CQRS.Handlers
{
    public class GetCategoryQueryHandler(IRepository<Category> _categoryRepository) : IQueryHandler<GetCategoryQuery, List<GetCategoryQueryResult>>
    {
        public async Task<List<GetCategoryQueryResult>> HandleAsync(GetCategoryQuery query)
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories.Select(category => new GetCategoryQueryResult
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                ImageUrl = category.ImageUrl
            }).ToList();
        }
    }
}
