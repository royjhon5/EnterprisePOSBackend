using EnterprisePOS.API.Constants;
using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.Entities.User;
using EnterprisePOS.API.Models.DTO.User;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.AuthServices;
using EnterprisePOS.API.Services.Validations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Cryptography;

namespace EnterprisePOS.API.Application.Commands.User
{
    public class RefreshTokenCommandHandler
        : IRequestHandler<RefreshTokenCommand, CommandResult<RefreshTokenResponseDTO>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;
        private readonly IAuthService _authService;

        public RefreshTokenCommandHandler(
            EnterprisePOSDbContext context,
            IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task<CommandResult<RefreshTokenResponseDTO>> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.Request.RefreshToken, nameof(request.Request.RefreshToken), true)
                     .Min(1)
                     .Max(1000);

            if (validator.ContainsError())
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var existingRefreshToken = await _context.RefreshTokens
                .AsTracking()
                .Include(x => x.User)
                .FirstOrDefaultAsync(
                    x => x.Token == request.Request.RefreshToken,
                    cancellationToken);

            if (existingRefreshToken is null)
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "Invalid refresh token."
                    }
                };
            }

            if (existingRefreshToken.IsUsed)
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "Refresh token has already been used."
                    }
                };
            }

            if (existingRefreshToken.RevokedAt.HasValue)
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "Refresh token has been revoked."
                    }
                };
            }

            if (existingRefreshToken.ExpiresAt <= DateTime.UtcNow)
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "Refresh token has expired."
                    }
                };
            }

            var user = existingRefreshToken.User;

            if (user is null)
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "User not found."
                    }
                };
            }

            if (user.IsDeleted)
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.Forbidden,
                    ValidatorError = new ValidationError
                    {
                        Message = "User account is no longer available."
                    }
                };
            }

            if (user.IsDisabled)
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.Forbidden,
                    ValidatorError = new ValidationError
                    {
                        Message = "User account is currently disabled."
                    }
                };
            }

            var roles = await _context.UserRoles
                .Where(x => x.UserId == user.Id)
                .Join(
                    _context.Roles,
                    userRole => userRole.RoleId,
                    role => role.Id,
                    (userRole, role) => role.Name)
                .ToListAsync(cancellationToken);

            if (!roles.Any())
            {
                return new CommandResult<RefreshTokenResponseDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    ValidatorError = new ValidationError
                    {
                        Message = "User role not found."
                    }
                };
            }

            var roleType = roles.First()!;
            var newAccessToken = _authService.GenerateJwtToken(user.Id, roleType, user.TenantId);

            var newRefreshTokenValue = GenerateRefreshToken();
            var refreshTokenValidityInDays = 30;
            var newRefreshTokenExpiry = DateTime.UtcNow.AddDays(refreshTokenValidityInDays);

            existingRefreshToken.IsUsed = true;
            existingRefreshToken.RevokedAt = DateTime.UtcNow;

            var newRefreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshTokenValue,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = newRefreshTokenExpiry,
                IsUsed = false
            };

            await _context.RefreshTokens.AddAsync(newRefreshToken, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return new CommandResult<RefreshTokenResponseDTO>
            {
                StatusCode = HttpStatusCode.OK,
                Response = new RefreshTokenResponseDTO
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshTokenValue,
                    AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    RefreshTokenExpiresAt = newRefreshTokenExpiry
                }
            };
        }

        private static string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }
}
