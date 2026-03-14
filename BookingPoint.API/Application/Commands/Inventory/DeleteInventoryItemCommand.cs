using MediatR;

namespace BookingPoint.API.Application.Commands.Inventory
{
    public record DeleteInventoryItemCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
