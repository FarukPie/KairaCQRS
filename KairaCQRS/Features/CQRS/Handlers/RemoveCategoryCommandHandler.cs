using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Dispatchers;
using KairaCQRS.Features.CQRS.Commands;
using KairaCQRS.Repositories;

namespace KairaCQRS.Features.CQRS.Handlers
{
    public class RemoveCategoryCommandHandler(IRepository<Category> _repository) : ICommandHandler<RemoveCategoryCommand>
    {

        public async Task HandleAsync(RemoveCategoryCommand command)
        {
            await _repository.DeleteAsync(command.Id);
        }
    }
}
