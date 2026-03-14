using EnterprisePOS.API.Models.DTO.AppSettings;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.AppSettings
{
    public record UpdateAppSettingsHeaderColorCommand(long Id, UpdateAppSettingsDTO UpdateAppSettings) : IRequest<CommandResult<bool>>
    {
    }
}
