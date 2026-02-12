using TaskManagmentSystem.Application.DTOs.Filters;
using TaskManagmentSystem.Application.DTOs.Requests;
using TaskManagmentSystem.Application.DTOs.Requests.User;
using TaskManagmentSystem.Application.DTOs.Response;

namespace TaskManagmentSystem.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<GetPageResponse<UserResponse>> GetPageAsync(PageRequest<UserFilter> request);
        Task<UserResponse> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateUserRequest request);
        Task UpdateAsync(UpdateUserRequest request);
        Task DeleteAsync(int id);
    }
}
