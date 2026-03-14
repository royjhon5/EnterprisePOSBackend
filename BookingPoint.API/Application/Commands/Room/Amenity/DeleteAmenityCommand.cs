using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Amenity
{
    public record DeleteAmenityCommand(int Id, string Type): IRequest<CommandResult<bool>>
    {
    }
}
