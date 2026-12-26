namespace ToDo.Infrastructure.Persistance.Entity
{
    public class BaseAuditableEntity : BaseEntity
    {
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdateAt { get; set; }
        public string CreateBy { get; set; }
        public string? UpdateBy { get; set; }
    }

}
