using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.DTOs.Filters
{
    public class TaskItemFilter
    {
        public string? Title { get; set; }
        public string? ReferenceCode { get; set; }
        public int? OwnerUserId { get; set; }
        public TaskItemStatus? Status { get; set; }
    }
}
