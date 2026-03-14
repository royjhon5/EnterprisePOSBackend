using EnterprisePOS.API.Models.DTO.AppSettings;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.AppSettings
{
    public record CreateAppSettingsCommand(AppSettingsDTO AppSettings) : IRequest<CommandResult<long>>
    {
    }
}
