using EnterprisePOS.API.Models.DTO.User;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.User
{
    public record LoginUserCommand(LoginCredentialDTO Login) : IRequest<CommandResult<LoginUserDTO>>
    {
    }
}
