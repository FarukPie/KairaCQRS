using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Features.Mediator.Commands;
using KairaCQRS.Repositories;
using MediatR;

namespace KairaCQRS.Features.Mediator.Handlers
{
    public class RemoveProductCommandHandler(IRepository<Product> _repository) : IRequestHandler<RemoveProductCommand>
    {
        public async Task Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {
            await _repository.DeleteAsync(request.Id);
        }
    }
}
