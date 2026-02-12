using System.ComponentModel.DataAnnotations;
using TaskManagmentSystem.Application.Attributes;
using TaskManagmentSystem.Domain.Constants;

namespace TaskManagmentSystem.Application.DTOs.Requests.TaskItem
{
    public class CreateTaskItemRequest
    {
        [RequiredField]
        [MaxStringLength(TaskItemConstraints.TitleMaxLength)]
        [MinLength(TaskItemConstraints.TitleMinLength)]
        public string? Title { get; set; }

        [MaxStringLength(TaskItemConstraints.DescriptionMaxLength)]
        public string? Description { get; set; }

        [Positive]
        public int? OwnerUserId { get; set; }
    }
}
