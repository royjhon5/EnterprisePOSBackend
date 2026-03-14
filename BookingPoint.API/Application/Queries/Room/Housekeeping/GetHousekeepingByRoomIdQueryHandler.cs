using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Models.DTO.Room;
using EnterprisePOS.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Application.Queries.Room.Housekeeping
{
    public class GetHousekeepingByRoomIdQueryHandler: IRequestHandler<GetHousekeepingByRoomIdQuery, QueryResult<List<CreateHousekeepingTasksResultDTO>>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public GetHousekeepingByRoomIdQueryHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<QueryResult<List<CreateHousekeepingTasksResultDTO>>> Handle(GetHousekeepingByRoomIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.HousekeepingTasks.Where(c => c.RoomId == request.RoomId)
                .Take(request.Take)
                .OrderByDescending(c => c.CompletedDate)
                .ToListAsync();

            return new QueryResult<List<CreateHousekeepingTasksResultDTO>>
            {
                Response = result.Select(c => new CreateHousekeepingTasksResultDTO
                {
                    Id = c.Id,
                    ApplicationUserId = c.ApplicationUserId,
                    CompletedDate = c.CompletedDate,
                    Notes = c.Notes,
                    RoomId = c.RoomId,
                    Status = c.Status,
                    TaskType = c.TaskType   
                }).ToList()
            };
        }
    }
}
