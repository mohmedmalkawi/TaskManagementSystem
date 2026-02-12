using TaskManagmentSystem.Application.DTOs.Requests.TaskItem;
using TaskManagmentSystem.Application.DTOs.Response;
using TaskManagmentSystem.Application.Interfaces;
using TaskManagmentSystem.Domain.Entities;

namespace TaskManagmentSystem.Application.Mappings
{
    public static class TaskItemMappings
    {
        public static IQueryable<TaskItemResponse> ProjectToResponse(this IQueryable<TaskItem> query)
        {
            return query.Select(taskItem => new TaskItemResponse
            {
                Id = taskItem.Id,
                Title = taskItem.Title,
                ReferenceCode = taskItem.ReferenceCode,
                Status = taskItem.Status,
                OwnerUserId = taskItem.OwnerUserId,
                OwnerUser = taskItem.OwnerUser.ToUserResponse()
            });
        }
        public static TaskItemResponse ToTaskItemResponse(this TaskItem entity)
        {
            var response = new TaskItemResponse()
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                Status = entity.Status,
                ReferenceCode = entity.ReferenceCode,
                OwnerUserId = entity.OwnerUserId,
                OwnerUser = entity.OwnerUser?.ToUserResponse() ?? null
            };

            return response;
        }

        public static TaskItem ToEntity(this CreateTaskItemRequest request, IUserSession session)
        {
            return new TaskItem(request.Title, request.Description, request.OwnerUserId, session.UserId);
        }
    }
}
