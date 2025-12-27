using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Dispatchers;
using KairaCQRS.Features.CQRS.Queries;
using KairaCQRS.Features.CQRS.Results.CategoryResults;
using KairaCQRS.Repositories;

namespace KairaCQRS.Features.CQRS.Handlers
{
    public class GetCategoryByIdQueryHandler : IQueryHandler<GetCategoryByIdQuery, GetCategoryByIdQueryResult>
    {
        private readonly IRepository<Category> _repository;

        public GetCategoryByIdQueryHandler(IRepository<Category> repository)
        {
            _repository = repository;
        }

        public async Task<GetCategoryByIdQueryResult> HandleAsync(GetCategoryByIdQuery query)
        {
            var category = await _repository.GetByIdAsync(query.Id);

            return new GetCategoryByIdQueryResult
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                ImageUrl = category.ImageUrl

            };


        }

    }
}
