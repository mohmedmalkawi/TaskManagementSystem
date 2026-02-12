using TaskManagmentSystem.Domain.Constants;
using TaskManagmentSystem.Domain.Entities.Base;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Domain.Entities
{
    public class TaskItem : StatefulEntity
    {
        public string? Title { get; private set; }
        public string? Description { get; private set; }
        public TaskItemStatus? Status { get; private set; }
        public string? ReferenceCode { get; private set; }
        public int? OwnerUserId { get; private set; }
        public virtual User? OwnerUser { get; private set; }
       
        public void Update(string? title, string? description, TaskItemStatus status, int? OwnerUserId, int updatedBy)
        {
            Validate(title,
                      description,
                      TaskItemStatus.New,
                      OwnerUserId);

            Title = title;
            Description = description;
            this.OwnerUserId = OwnerUserId;
            Status = status;

            UpdatedBy = updatedBy;
            UpdatedDate = DateTime.Now;
        }
       
        public void UpdateStatus(TaskItemStatus status, int updatedBy)
        {
            ValidateStatus(status: status);

            Status = status;

            UpdatedBy = updatedBy;
            UpdatedDate = DateTime.Now;
        }

        public void Delete(int deletedBy)
        {
            IsDeleted = true;

            UpdatedBy = deletedBy;
            UpdatedDate = DateTime.Now;
        }
       
        protected TaskItem() { }
       
        public TaskItem(string? title, string? description, int? ownerUserId, int? createdBy)
        {
            Validate(title: title,
                     description: description,
                     status: TaskItemStatus.New,
                     OwnerUserId: ownerUserId);

            Title = title;
            Description = description;
            OwnerUserId = ownerUserId;

            Status = TaskItemStatus.New;
            GenerateReferenceCode();

            CreatedBy = createdBy;
            CreatedDate = DateTime.Now;
        }

        private void GenerateReferenceCode()
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var randomPart = Guid.NewGuid().ToString("N")[..7].ToUpper();

            ReferenceCode = $"WI-{timestamp}-{randomPart}";
        }
        
        private static void Validate(string? title, string? description, TaskItemStatus status, int? OwnerUserId)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new Exception("Title is required");

            if (title.Length > TaskItemConstraints.TitleMaxLength)
                throw new Exception($"Title cannot exceed {TaskItemConstraints.TitleMaxLength} characters");

            if (description is not null && description.Length > TaskItemConstraints.DescriptionMaxLength)
                throw new Exception($"Description cannot exceed {TaskItemConstraints.DescriptionMaxLength} characters");

            // Assigned user is optional, but if provided it must be valid
            if (OwnerUserId.HasValue && OwnerUserId <= 0)
                throw new Exception("Assigned user id must be a positive value");

            ValidateStatus(status);
        }

        private static void ValidateStatus(TaskItemStatus status)
        {
            if (!Enum.IsDefined(typeof(TaskItemStatus), status))
                throw new Exception("Invalid workItem status");
        }
    }
}
