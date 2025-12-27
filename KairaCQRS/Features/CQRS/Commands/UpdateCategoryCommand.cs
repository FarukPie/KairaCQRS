using KairaCQRS.Dispatchers.Markers;

namespace KairaCQRS.Features.CQRS.Commands
{
    public class UpdateCategoryCommand : ICommand
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ImageUrl { get; set; }
    }
}
