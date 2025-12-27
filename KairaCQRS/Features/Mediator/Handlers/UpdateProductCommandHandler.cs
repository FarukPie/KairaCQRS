using AutoMapper;
using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Features.Mediator.Commands;
using KairaCQRS.Repositories;
using MediatR;

namespace KairaCQRS.Features.Mediator.Handlers
{
    public class UpdateProductCommandHandler(IRepository<Product> _repository, IMapper _mapper) : IRequestHandler<UpdateProductCommand>
    {
        public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<Product>(request);
            await _repository.UpdateAsync(product);
        }
    }
}
