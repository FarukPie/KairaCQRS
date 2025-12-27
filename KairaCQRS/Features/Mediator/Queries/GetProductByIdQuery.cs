using KairaCQRS.Features.Mediator.Results;
using MediatR;

namespace KairaCQRS.Features.Mediator.Queries
{
    public class GetProductByIdQuery(int id) : IRequest<GetProductByIdQueryResult>
    {
        public int Id { get; set; } = id;
    }
}
