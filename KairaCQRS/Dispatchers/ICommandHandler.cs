using KairaCQRS.Dispatchers.Markers;

namespace KairaCQRS.Dispatchers
{
    public interface ICommandHandler<in TCommand> where TCommand : ICommand
    {

        Task HandleAsync(TCommand command);
    }
}
