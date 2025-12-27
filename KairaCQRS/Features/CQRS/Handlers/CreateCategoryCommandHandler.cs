using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Dispatchers;
using KairaCQRS.Features.CQRS.Commands;
using KairaCQRS.Repositories;

namespace KairaCQRS.Features.CQRS.Handlers
{
    public class CreateCategoryCommandHandler(IRepository<Category> _repository) : ICommandHandler<CreateCategoryCommand>
    {

        public async Task HandleAsync(CreateCategoryCommand command)
        {
            var category = new Category
            {
                CategoryName = command.CategoryName,
                ImageUrl = command.ImageUrl
            };

            await _repository.CreateAsync(category);
        }

    }
}
