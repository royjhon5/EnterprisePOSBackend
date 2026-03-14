using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Services;
using BookingPoint.API.Services.Validations.Props;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Comment
{
    public class CreateRoomCommentCommandHandler : IRequestHandler<CreateRoomCommentCommand, CommandResult<long>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;

        public CreateRoomCommentCommandHandler(BookingPointDbContext context)
        {
            _context = context;
        }

        public async Task<CommandResult<long>> Handle(CreateRoomCommentCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.Name, nameof(request.Name), true).Min(1).Max(175);
            validator.IsNumber(request.RoomId, nameof(request.RoomId), true).Min(1).Max(10);

            if (validator.ContainsError())
            {
                return new CommandResult<long>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.Comments.AddAsync(new Domain.Entities.Rooms.Comment()
            {
                RoomId = request.RoomId,
                Name = request.Name,
            });

            await _context.SaveChangesAsync();

            return new CommandResult<long>
            {
                Response = result.Entity.Id
            };
        }
    }
}
