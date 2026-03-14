using BookingPoint.API.Models.DTO.AppSettings;
using MediatR;

namespace BookingPoint.API.Application.Commands.AppSettings
{
    public record CreateAppSettingsCommand(AppSettingsDTO AppSettings) : IRequest<CommandResult<long>>
    {
    }
}
