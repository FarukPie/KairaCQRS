using AutoMapper;
using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Features.Mediator.Queries;
using KairaCQRS.Features.Mediator.Results;
using KairaCQRS.Repositories;
using MediatR;

namespace KairaCQRS.Features.Mediator.Handlers
{
    public class GetProductByIdQueryHandler(IRepository<Product> _repository, IMapper _mapper) : IRequestHandler<GetProductByIdQuery, GetProductByIdQueryResult>
    {
        public async Task<GetProductByIdQueryResult> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);
            return _mapper.Map<GetProductByIdQueryResult>(product);


        }
    }
}
