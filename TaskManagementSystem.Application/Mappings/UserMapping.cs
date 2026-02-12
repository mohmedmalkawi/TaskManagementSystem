using TaskManagmentSystem.Application.DTOs.Requests.User;
using TaskManagmentSystem.Application.DTOs.Response;
using TaskManagmentSystem.Application.Interfaces;
using TaskManagmentSystem.Domain.Entities;

namespace TaskManagmentSystem.Application.Mappings
{
    public static class UserMapping
    {
        public static User ToUserEntity(this CreateUserRequest request, IUserSession session)
        {
            return new User(request.Name,
                             request.Email,
                             request.Role,
                             session.UserId);
        }

        public static IQueryable<UserResponse> ProjectToResponse(this IQueryable<User> query)
        {
            return query.Select(user => user.ToUserResponse() ?? new UserResponse());
        }

        public static UserResponse? ToUserResponse(this User? entity)
        {
            if (entity is null)
                return null;

            var response = new UserResponse()
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Role = entity.Role
            };

            return response;
        }
    }
}
