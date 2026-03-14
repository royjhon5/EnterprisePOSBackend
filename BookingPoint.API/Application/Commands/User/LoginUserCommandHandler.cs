using BookingPoint.API.Constants;
using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Domain.Entities.User;
using BookingPoint.API.Models.DTO.User;
using BookingPoint.API.Services;
using BookingPoint.API.Services.AuthServices;
using BookingPoint.API.Services.Validations.Props;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BookingPoint.API.Application.Commands.User
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, CommandResult<LoginUserDTO>>, IMediatorHandler
    {
        private readonly BookingPointDbContext _context;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuthService _authService;

        public LoginUserCommandHandler(SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IAuthService authService,
            BookingPointDbContext context)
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
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            
             
            var result = await _signInManager.PasswordSignInAsync(request.Login.UserName,
             request.Login.Password,
             isPersistent: false,
             lockoutOnFailure: true);

            

            if (result.Succeeded)
            {
                var user = await _userManager.FindByNameAsync(request.Login.UserName);

                if (user is null) return new CommandResult<LoginUserDTO>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "User not found!"
                    }
                };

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

                var roles = await _userManager.GetRolesAsync(user);

                if (!roles.Any()) return new CommandResult<LoginUserDTO>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "User role not found!"
                    }
                };

                if (user.IsDisabled.HasValue && user.IsDisabled.Value || user.IsDeleted)
                {
                    return new CommandResult<LoginUserDTO>
                    {
                        StatusCode = System.Net.HttpStatusCode.Forbidden,
                        ValidatorError =
                        {
                            Message = "Your account is currently disabled!"
                        }
                    };
                }

                string roleType = roles.FirstOrDefault()!;
                string token = _authService.GenerateJwtToken(user.Id, roleType, user.TenantId);

                return new CommandResult<LoginUserDTO>
                {
                    Response = new LoginUserDTO
                    {
                        TenantId = user.TenantId,
                        Token = token,
                        UserId = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email!,
                        MobileNumber = user.MobileNumber,
                        RoleType = roles.FirstOrDefault()!
                    },
                    StatusCode = System.Net.HttpStatusCode.OK
                };
            }


            return new CommandResult<LoginUserDTO>
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                ValidatorError = new ValidationError
                {
                    Message = result.IsLockedOut
                    ? "Account is locked due to multiple failed attempts."
                    : "Invalid username or password."
                }
            };
        }
    }
}
