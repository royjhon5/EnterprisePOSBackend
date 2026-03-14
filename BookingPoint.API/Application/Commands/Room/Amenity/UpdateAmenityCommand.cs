using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Amenity
{
    public record UpdateAmenityCommand(int Id, string Name, string Type): IRequest<CommandResult<bool>>
    {
    }
}
