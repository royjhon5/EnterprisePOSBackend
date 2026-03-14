using BookingPoint.API.Constants;
using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Services;
using BookingPoint.API.Services.Validations.Props;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room
{
    public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public CreateRoomCommandHandler(BookingPointDbContext context)
        {
            _context = context;
        }
         
        public async Task<CommandResult<long>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.Room.Name, nameof(request.Room.Name), true).Min(1).Max(175);
            validator.IsString(request.Room.Number, nameof(request.Room.Number), true).Min(1).Max(75);
            validator.IsString(request.Room.Type, nameof(request.Room.Type), true).Min(1).Max(75);
            validator.IsString(request.Room.Description!, nameof(request.Room.Description), true).Min(1).Max(250);
            validator.IsNumber(request.Room.Capacity, nameof(request.Room.Capacity), true).Min(1).Max(10);
            validator.IsDecimal(request.Room.BasePrice, nameof(request.Room.BasePrice), true).Min(1).Max(10);

            if (validator.ContainsError())
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.Rooms.AddAsync(new Domain.Entities.Rooms.Room()
            {
                Name = request.Room.Name,
                Number = request.Room.Number,
                Type = request.Room.Type,
                Description = request.Room.Description,
                Capacity = request.Room.Capacity,
                BasePrice = request.Room.BasePrice,
                Ratings = request.Room.Ratings,
                Status = RoomStatus.AVAILABLE
            });

            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = result.Entity.Id
            };
        }
    }
}
