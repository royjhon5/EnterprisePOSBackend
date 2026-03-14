using BookingPoint.API.Models.DTO.AppSettings;
using MediatR;

namespace BookingPoint.API.Application.Commands.AppSettings
{
    public record UpdateAppSettingsHeaderColorCommand(long Id, UpdateAppSettingsDTO UpdateAppSettings) : IRequest<CommandResult<bool>>
    {
    }
}
