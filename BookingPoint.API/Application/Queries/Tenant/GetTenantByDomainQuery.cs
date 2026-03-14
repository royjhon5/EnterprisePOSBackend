using BookingPoint.API.Models.DTO.Tenant;
using MediatR;

namespace BookingPoint.API.Application.Queries.Tenant
{
    public record GetTenantByDomainQuery(string Domain): IRequest<QueryResult<CreateTenantResultDTO>>
    {
    }
}
