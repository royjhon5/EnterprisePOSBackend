using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Models.DTO.Tenant;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace EnterprisePOS.API.Application.Queries.Tenant
{
    public class GetTenantByDomainQueryHandler : IRequestHandler<GetTenantByDomainQuery, QueryResult<CreateTenantResultDTO>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public GetTenantByDomainQueryHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<QueryResult<CreateTenantResultDTO>> Handle(GetTenantByDomainQuery request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsString(request.Domain, nameof(request.Domain), true).Min(1).Max(175);

            if (validator.ContainsError())
            {
                return new QueryResult<CreateTenantResultDTO>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            var result = await _context.Tenants.Include(c =>c.TenantSettings)
                .FirstOrDefaultAsync(c => c.Domain.ToLower() == request.Domain.ToLower());

            if (result is null) return new QueryResult<CreateTenantResultDTO>
            {
                StatusCode = System.Net.HttpStatusCode.BadRequest,
                ValidatorError = new Constants.ValidationError
                {
                    Message = "Record not found!"
                }
            };

            return new QueryResult<CreateTenantResultDTO>
            {
                Response = new CreateTenantResultDTO
                {
                    Address = result.Address,
                    City = result.City,
                    Name = result.Name,
                    Code = result.Code,
                    ContactNumber = result.ContactNumber,
                    Description = result.Description,
                    Domain = result.Domain,
                    Email = result.Email,
                    Id = result.Id,
                    Region = result.Region,
                    Settings = result.TenantSettings?.Select(c => new CreateTenantSettingsResultDTO
                    {
                        Id = c.Id,
                        Key = c.Key,
                        Value = c.Value,
                    }).ToList()
                }
            };
        }
    }
}
