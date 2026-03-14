using BookingPoint.API.Models.DTO.User;
using MediatR;

namespace BookingPoint.API.Application.Commands.User
{
    public record LoginUserCommand(LoginCredentialDTO Login) : IRequest<CommandResult<LoginUserDTO>>
    {
    }
}
