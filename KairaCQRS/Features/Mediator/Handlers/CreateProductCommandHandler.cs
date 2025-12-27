using AutoMapper;
using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Features.Mediator.Commands;
using KairaCQRS.Repositories;
using MediatR;

namespace KairaCQRS.Features.Mediator.Handlers
{
    public class CreateProductCommandHandler(IRepository<Product> _repository, IMapper _mapper) : IRequestHandler<CreateProductCommand>
    {
        public async Task Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<Product>(request);

            await _repository.CreateAsync(product);

        }
    }
}
