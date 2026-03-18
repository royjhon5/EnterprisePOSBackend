using EnterprisePOS.API.Models.DTO.User;
using MediatR;

namespace EnterprisePOS.API.Application.Commands.User
{
    public record RefreshTokenCommand(RefreshTokenRequestDTO Request)
        : IRequest<CommandResult<RefreshTokenResponseDTO>>
    {
    }
}
