using KairaCQRS.Dispatchers.Markers;

namespace KairaCQRS.Dispatchers
{
    public interface IDispatcher
    {
        Task SendAsync<TCommand>(TCommand command) where TCommand : ICommand;

        Task<TResult> SendAsync<TResult>(IQuery<TResult> query);
    }
}
