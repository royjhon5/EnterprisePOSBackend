using EnterprisePOS.API.Models.DTO.Room;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.Room.Amenity
{
    public record CreateAmenityCommand(CreateAmenitiesDTO Amenity, string Type) : IRequest<CommandResult<long>>
    {
    }
}
