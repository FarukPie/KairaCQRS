using MediatR;

namespace KairaCQRS.Features.Mediator.Commands
{
    public class RemoveProductCommand(int id) : IRequest
    {
        public int Id { get; set; } = id;
    }
}
