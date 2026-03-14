using EnterprisePOS.API.Constants;
using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Models.DTO.Room;
using EnterprisePOS.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Application.Queries.Room
{
    public class GetRoomsBySearchQueryHandler : IRequestHandler<GetRoomsBySearchQuery, QueryResult<List<CreateRoomResultDTO>>>, IMediatorHandler
    {
        private readonly EnterprisePOSDbContext _context;

        public GetRoomsBySearchQueryHandler(EnterprisePOSDbContext context)
        {
            _context = context;
        }

        public async Task<QueryResult<List<CreateRoomResultDTO>>> Handle(GetRoomsBySearchQuery request, CancellationToken cancellationToken)
        {
            var rooms = await _context.Rooms
                .Include(c => c.Images)
                .Include(c => c.Highlights)
                .Include(c => c.Facilities)
                .Where(c => c.Status == RoomStatus.AVAILABLE)
                .Take(request.Take)
                .ToListAsync();

            var rules = await _context.RoomPricingRules
                .Where(r => r.IsActive &&
                            request.StartDate <= r.EndDate &&
                            request.EndDate >= r.StartDate)
                .ToListAsync(cancellationToken);

            var results = rooms.Select(room =>
            {
                var matchingRule = rules
                    .Where(r => r.RoomId == null || r.RoomId == room.Id)
                    .OrderByDescending(r => r.DiscountPercentage)
                    .FirstOrDefault();

                decimal finalPrice = room.BasePrice;

                if (matchingRule != null)
                {
                    if (matchingRule.FixedPrice.HasValue)
                        finalPrice = matchingRule.FixedPrice.Value;
                    else if (matchingRule.PriceMultiplier.HasValue)
                        finalPrice = room.BasePrice * matchingRule.PriceMultiplier.Value;
                    else if (matchingRule.DiscountPercentage.HasValue)
                        finalPrice = room.BasePrice - room.BasePrice * (matchingRule.DiscountPercentage.Value / 100m);
                }

                return new CreateRoomResultDTO
                {
                    Id = room.Id,
                    Name = room.Name,
                    Type = room.Type,
                    Capacity = room.Capacity,
                    Description = room.Description,
                    Number = room.Number,
                    BasePrice = room.BasePrice,
                    EffectivePrice = finalPrice,
                    AppliedRuleName = matchingRule?.RuleName,
                    AppliedRuleId = matchingRule?.Id,
                    PrimaryImageUrl = room.PrimaryImageUrl,
                    Ratings = room.Ratings,
                    Images = room.Images?.Select(i => new CreateRoomImagesResultDTO
                    {
                        Id = i.Id,
                        Url = i.ImageUrl
                    }).ToList(),
                    Facilities = room.Facilities?.Select(i => new CreateFacilityResultDTO
                    {
                        Id = i.Id,
                        Name = i.Name
                    }).ToList(),
                    Highlights = room.Highlights?.Select(i => new CreateFacilityResultDTO
                    {
                        Id = i.Id,
                        Name = i.Name
                    }).ToList(),
                    Comments = room.Comments?.Select(i => new CreateFacilityResultDTO
                    {
                        Id = i.Id,
                        Name = i.Name
                    }).ToList(),
                };
            }).ToList();

            return new QueryResult<List<CreateRoomResultDTO>>
            {
                Response = results,
            };
        }
    }
}
