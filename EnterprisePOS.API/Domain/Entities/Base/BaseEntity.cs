using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using EnterprisePOS.API.Extensions;

namespace EnterprisePOS.API.Domain.Entities.Base
{
    public class BaseEntity
    {
        public BaseEntity()
        {
            DateCreated = DateTime.UtcNow.TimeZone();
            LastModifiedDate = DateTime.UtcNow.TimeZone();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public long Id { get; set; } = default;
        public DateTimeOffset DateCreated { set; get; }
        public string? CreatedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? LastModifiedById { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
