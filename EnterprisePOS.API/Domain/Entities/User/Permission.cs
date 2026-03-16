using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.User
{
    public class Permission : BaseEntity
    {
        public string Code { get; set; } = default!; // e.g. Sales.Create
        public string Name { get; set; } = default!;
        public string Group { get; set; } = default!; // e.g. Sales, Inventory, Reports
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
