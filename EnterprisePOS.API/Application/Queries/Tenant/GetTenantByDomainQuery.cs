using EnterprisePOS.API.Models.DTO.Tenant;
using MediatR;

namespace EnterprisePOS.API.Application.Queries.Tenant
{
    public record GetTenantByDomainQuery(string Domain): IRequest<QueryResult<CreateTenantResultDTO>>
    {
    }
}
