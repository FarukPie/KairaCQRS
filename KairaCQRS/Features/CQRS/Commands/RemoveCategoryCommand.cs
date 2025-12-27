using KairaCQRS.Dispatchers.Markers;

namespace KairaCQRS.Features.CQRS.Commands
{
    public class RemoveCategoryCommand(int id) : ICommand
    {
        public int Id { get; set; } = id;


    }
}
