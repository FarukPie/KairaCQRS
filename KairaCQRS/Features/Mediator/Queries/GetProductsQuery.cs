using KairaCQRS.Features.Mediator.Results;
using MediatR;

namespace KairaCQRS.Features.Mediator.Queries
{
    public class GetProductsQuery : IRequest<List<GetProductsQueryResult>>
    {
    }
}
