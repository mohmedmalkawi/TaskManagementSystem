using Microsoft.Extensions.Options;
using TaskManagmentSystem.Application.DTOs.Filters;
using TaskManagmentSystem.Application.DTOs.Requests;
using TaskManagmentSystem.Application.DTOs.Requests.User;
using TaskManagmentSystem.Application.DTOs.Response;
using TaskManagmentSystem.Application.Exceptions;
using TaskManagmentSystem.Application.Extensions;
using TaskManagmentSystem.Application.Interfaces;
using TaskManagmentSystem.Application.Interfaces.Repositories;
using TaskManagmentSystem.Application.Interfaces.Services;
using TaskManagmentSystem.Application.Mappings;
using TaskManagmentSystem.Application.Settings;
using TaskManagmentSystem.Domain.Entities;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationSettings _setting;
        private readonly IRepository<User> _repository;
        private readonly IUserSession _session;

        public UserService(IOptions<ApplicationSettings> options, IUserSession session, IRepository<User> repository)
        {
            _session = session;
            _repository = repository;
            _setting = options.Value;
        }

        public async Task<UserResponse> GetByIdAsync(int id)
        {
            ValidateRequest(id);

            return await _repository.GetAsync(user => user.Id == id, user => user.ToUserResponse()) 
                ?? throw new NotFoundException(ApplicationErrors.UserNotFound);
        }

        public async Task<GetPageResponse<UserResponse>> GetPageAsync(PageRequest<UserFilter> request)
        {
            ValidateRequest(request);

            var pageResult = await _repository.GetPageAsync(query =>

                            query.ApplyUserFilter(request.Filter).ProjectToResponse(),

                            request.PageIndex,

                            request.PageSize);

            return new GetPageResponse<UserResponse>
            {
                Data = pageResult.Data.ToList(),

                TotalCount = pageResult.TotalCount
            };
        }

        public async Task<int> CreateAsync(CreateUserRequest request)
        {
            await ValidateEmailAvailability(request);

            return await _repository.AddAsync(request.ToUserEntity(_session));
        }

        public async Task DeleteAsync(int id)
        {
            ValidateRequest(id);

            var user = await _repository.GetAsync(user => user.Id == id)
                ?? throw new NotFoundException(ApplicationErrors.UserNotFound);

            user.Delete(_session.UserId);
        }

        public async Task UpdateAsync(UpdateUserRequest request)
        {

            await ValidateEmailAvailability(request);

            var user = await _repository.GetAsync(user => user.Id == request.Id)
                ?? throw new NotFoundException(ApplicationErrors.UserNotFound);

            user.Update(request.Name,
                        request.Email,
                        role: request.Role,
                        _session.UserId);
        }

        private void ValidateRequest(int id)
        {
            if (id <= 0)
                throw new RequestValidationException(ApplicationErrors.InvalidValue("Id"));

            if (_session.UserRole == UserRole.User && id != _session.UserId)
                throw new ForbiddenException(ApplicationErrors.AccessDenied);
        }

        public void ValidateRequest(PageRequest<UserFilter> request)
        {
            if (request == null)
                throw new RequestValidationException(ApplicationErrors.RequestIsRequired);

            if (request.PageSize == _setting.MaxPageSize)
                throw new RequestValidationException(ApplicationErrors.ExceedPageSizeLimit(_setting.MaxPageSize));
        }

        private async Task ValidateEmailAvailability(CreateUserRequest request)
        {
            if (await _repository.AnyAsync(x => x.Email == request.Email!))
                throw new ConflictException(ApplicationErrors.EmailAlreadyExists);
        }
    }
}
