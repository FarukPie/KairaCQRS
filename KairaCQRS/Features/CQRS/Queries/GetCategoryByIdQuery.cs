using KairaCQRS.Dispatchers.Markers;
using KairaCQRS.Features.CQRS.Results.CategoryResults;

namespace KairaCQRS.Features.CQRS.Queries
{
    public class GetCategoryByIdQuery : IQuery<GetCategoryByIdQueryResult>
    {
        public int Id { get; set; }

        public GetCategoryByIdQuery(int id)
        {
            Id = id;
        }
    }
}
