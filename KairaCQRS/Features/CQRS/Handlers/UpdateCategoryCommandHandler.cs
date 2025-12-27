using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Dispatchers;
using KairaCQRS.Features.CQRS.Commands;
using KairaCQRS.Repositories;

namespace KairaCQRS.Features.CQRS.Handlers
{
    public class UpdateCategoryCommandHandler(IRepository<Category> _repository) : ICommandHandler<UpdateCategoryCommand>
    {

        public async Task HandleAsync(UpdateCategoryCommand command)
        {
            var category = new Category
            {
                CategoryId = command.CategoryId,
                CategoryName = command.CategoryName,
                ImageUrl = command.ImageUrl
            };


            await _repository.UpdateAsync(category);
        }
    }
}
