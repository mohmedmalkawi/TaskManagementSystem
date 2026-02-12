namespace TaskManagmentSystem.Domain.Entities.Base
{
    public abstract class StatefulEntity : AuditableEntity
    {
        public bool IsActivated { get; protected set; } = true;
        public bool IsDeleted { get; protected set; }
    }
}
