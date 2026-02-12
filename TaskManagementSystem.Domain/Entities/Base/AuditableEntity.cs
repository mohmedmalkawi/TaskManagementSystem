namespace TaskManagmentSystem.Domain.Entities.Base
{
    public abstract class AuditableEntity : BaseEntity
    {
        public int? CreatedBy { get; protected set; }
        public int? UpdatedBy { get; protected set; }
        public DateTime? CreatedDate { get; protected set; }
        public DateTime? UpdatedDate { get; protected set; }
    }
}
