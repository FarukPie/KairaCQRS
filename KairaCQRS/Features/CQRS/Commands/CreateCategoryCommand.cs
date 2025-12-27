using KairaCQRS.Dispatchers.Markers;

namespace KairaCQRS.Features.CQRS.Commands
{
    public class CreateCategoryCommand : ICommand
    {
        public string CategoryName { get; set; }
        public string ImageUrl { get; set; }
    }
}
