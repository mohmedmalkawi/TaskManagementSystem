using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.DTOs.Response
{
    public class TaskItemResponse
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskItemStatus? Status { get; set; }
        public string? ReferenceCode { get; set; }
        public int? OwnerUserId { get; set; }
        public UserResponse? OwnerUser { get; set; }
    }
}
