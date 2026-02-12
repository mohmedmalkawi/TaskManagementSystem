using TaskManagmentSystem.Application.Attributes;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.DTOs.Requests.TaskItem
{
    public class UpdateTaskItemRequest : CreateTaskItemRequest
    {
        [RequiredField]
        [Positive]
        public int Id { get; set; }

        [RequiredField]
        [ValidateEnumDataType(typeof(TaskItemStatus))]
        public TaskItemStatus Status { get; set; }
    }
}
