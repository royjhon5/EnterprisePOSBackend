using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Services;
using BookingPoint.API.Services.Validations.Props;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Inventory
{
    public class CreateRoomInventoryCommandHandler: IRequestHandler<CreateRoomInventoryCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public CreateRoomInventoryCommandHandler(BookingPointDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<long>> Handle(CreateRoomInventoryCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.RoomInventory.RoomId, nameof(request.RoomInventory.RoomId), true).Min(1).Max(10);
            validator.IsNumber(request.RoomInventory.InventoryItemId, nameof(request.RoomInventory.InventoryItemId), true).Min(1).Max(10);
            validator.IsNumber(request.RoomInventory.Quantity, nameof(request.RoomInventory.Quantity), true).Min(1).Max(10);

            if (validator.ContainsError())
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.RoomInventories.AddAsync(new Domain.Entities.Rooms.RoomInventory()
            {
                InventoryItemId = request.RoomInventory.InventoryItemId,
                Quantity = request.RoomInventory.Quantity,
                RoomId = request.RoomInventory.RoomId,
            });

            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = result.Entity.Id 
            };
        }
    }
}
