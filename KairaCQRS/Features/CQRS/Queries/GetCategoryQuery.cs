using KairaCQRS.Dispatchers.Markers;
using KairaCQRS.Features.CQRS.Results.CategoryResults;

namespace KairaCQRS.Features.CQRS.Queries
{
    public class GetCategoryQuery : IQuery<List<GetCategoryQueryResult>>
    {
    }
}
