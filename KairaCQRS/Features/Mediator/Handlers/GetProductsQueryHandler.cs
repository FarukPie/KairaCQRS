using AutoMapper;
using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Features.Mediator.Queries;
using KairaCQRS.Features.Mediator.Results;
using KairaCQRS.Repositories;
using MediatR;

namespace KairaCQRS.Features.Mediator.Handlers
{
    public class GetProductsQueryHandler(IRepository<Product> _repository, IMapper _mapper) : IRequestHandler<GetProductsQuery, List<GetProductsQueryResult>>
    {
        public async Task<List<GetProductsQueryResult>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _repository.GetAllAsync(include: x => x.Category);

            return _mapper.Map<List<GetProductsQueryResult>>(products);
        }
    }
}
