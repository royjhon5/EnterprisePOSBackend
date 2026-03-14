using BookingPoint.API.Models.DTO.Room;
using MediatR;

namespace BookingPoint.API.Application.Commands.Room.Amenity
{
    public record CreateAmenityCommand(CreateAmenitiesDTO Amenity, string Type) : IRequest<CommandResult<long>>
    {
    }
}
