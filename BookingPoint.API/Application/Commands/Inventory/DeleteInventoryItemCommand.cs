using MediatR;

namespace EnterprisePOS.API.Application.Commands.Inventory
{
    public record DeleteInventoryItemCommand(long Id): IRequest<CommandResult<bool>>
    {
    }
}
