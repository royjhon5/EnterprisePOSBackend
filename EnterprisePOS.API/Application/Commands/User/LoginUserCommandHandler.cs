using EnterprisePOS.API.Constants;
using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.Entities.User;
using EnterprisePOS.API.Models.DTO.User;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.AuthServices;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace EnterprisePOS.API.Application.Commands.User
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, CommandResult<LoginUserDTO>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuthService _authService;

        public LoginUserCommandHandler(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IAuthService authService,
            EnterprisePOSDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _authService = authService;
            _context = context;
        }

        public async Task<CommandResult<LoginUserDTO>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.Login.UserName, nameof(request.Login.UserName), true).Min(1).Max(25);
            validator.IsString(request.Login.Password, nameof(request.Login.Password), true).Min(1).Max(75);

            if (validator.ContainsError())
            {
                return new CommandResult<LoginUserDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var user = await _userManager.FindByNameAsync(request.Login.UserName);

            if (user is null)
            {
                return new CommandResult<LoginUserDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "Invalid username or password."
                    }
                };
            }

            if (user.IsDeleted)
            {
                return new CommandResult<LoginUserDTO>
                {
                    StatusCode = HttpStatusCode.Forbidden,
                    ValidatorError = new ValidationError
                    {
                        Message = "Your account is no longer available."
                    }
                };
            }

            if (user.IsDisabled)
            {
                return new CommandResult<LoginUserDTO>
                {
                    StatusCode = HttpStatusCode.Forbidden,
                    ValidatorError = new ValidationError
                    {
                        Message = "Your account is currently disabled."
                    }
                };
            }

            if (!user.EmailConfirmed)
            {
                return new CommandResult<LoginUserDTO>
                {
                    StatusCode = HttpStatusCode.Forbidden,
                    ValidatorError = new ValidationError
                    {
                        Message = "Please confirm your email before signing in."
                    }
                };
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Login.Password, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                return new CommandResult<LoginUserDTO>
                {
                    StatusCode = HttpStatusCode.Forbidden,
                    ValidatorError = new ValidationError
                    {
                        Message = "Account is locked due to multiple failed attempts."
                    }
                };
            }

            if (!result.Succeeded)
            {
                return new CommandResult<LoginUserDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "Invalid username or password."
                    }
                };
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Any())
            {
                return new CommandResult<LoginUserDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "User role not found."
                    }
                };
            }

            var roleType = roles.First();
            var token = _authService.GenerateJwtToken(user.Id, roleType, user.TenantId);

            return new CommandResult<LoginUserDTO>
            {
                StatusCode = HttpStatusCode.OK,
                Response = new LoginUserDTO
                {
                    TenantId = user.TenantId,
                    AccessToken = token,
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email!,
                    MobileNumber = user.MobileNumber,
                    RoleType = roles.FirstOrDefault()!
                }
            };
        }
    }
}