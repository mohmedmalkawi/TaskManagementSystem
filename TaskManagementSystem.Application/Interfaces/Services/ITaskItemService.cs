using TaskManagmentSystem.Application.DTOs.Filters;
using TaskManagmentSystem.Application.DTOs.Requests;
using TaskManagmentSystem.Application.DTOs.Requests.TaskItem;
using TaskManagmentSystem.Application.DTOs.Response;

namespace TaskManagmentSystem.Application.Interfaces.Services
{
    public interface ITaskItemService
    {
        Task<GetPageResponse<TaskItemResponse>> GetPageAsync(PageRequest<TaskItemFilter> searchPageDto);
        Task<TaskItemResponse> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateTaskItemRequest request);
        Task UpdateAsync(UpdateTaskItemRequest request);
        Task UpdateStatusAsync(UpdateTaskItemStatusRequest request);
        Task DeleteAsync(int id);
    }
}
