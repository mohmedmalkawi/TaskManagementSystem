using Microsoft.Extensions.Options;
using TaskManagmentSystem.Application.DTOs.Filters;
using TaskManagmentSystem.Application.DTOs.Requests;
using TaskManagmentSystem.Application.DTOs.Requests.TaskItem;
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
    public class TaskItemService : ITaskItemService
    {
        private readonly ApplicationSettings _setting;
        private readonly IRepository<TaskItem> _taskItemRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IUserSession _session;

        public TaskItemService(
            IOptions<ApplicationSettings> options,
            IUserSession session,
            IRepository<User> userRepository,
            IRepository<TaskItem> taskItemRepository)
        {
            _setting = options.Value;
            _session = session;
            _taskItemRepository = taskItemRepository;
            _userRepository = userRepository;
        }

        public async Task<GetPageResponse<TaskItemResponse>> GetPageAsync(PageRequest<TaskItemFilter> request)
        {
            ValidateRequest(request);

            var taskItemResult = await _taskItemRepository.GetPageAsync(query =>

                                query.ApplyTaskItemFilter(request.Filter, _session).ProjectToResponse(),

                                request.PageIndex,

                                request.PageSize);


            return new GetPageResponse<TaskItemResponse>
            {
                Data = taskItemResult.Data.ToList(),
                TotalCount = taskItemResult.TotalCount
            };
        }

        public async Task<TaskItemResponse> GetByIdAsync(int id)
        {
            ValidateRequest(id);

            var taskItem = await _taskItemRepository.GetAsync(taskItem => taskItem.Id == id, taskItem => taskItem.ToTaskItemResponse())
                ?? throw new NotFoundException(ApplicationErrors.UserNotFound);

            EnsureUserCanAccessTaskItem(taskItem.OwnerUserId);

            return taskItem;
        }

        public async Task<int> CreateAsync(CreateTaskItemRequest request)
        {
            await ValidateTaskItemOwnerExistenceAsync(request.OwnerUserId);

            return await _taskItemRepository.AddAsync(request.ToEntity(_session));
        }

        public async Task UpdateAsync(UpdateTaskItemRequest request)
        {
            await ValidateTaskItemOwnerExistenceAsync(request.OwnerUserId);

            var taskItem = await GetValidatedTaskItem(request.Id);

            taskItem.Update(request.Title, request.Description, request.Status, request.OwnerUserId, _session.UserId);
        }

        public async Task UpdateStatusAsync(UpdateTaskItemStatusRequest request)
        {
            var taskItem = await GetValidatedTaskItem(request.Id);

            taskItem.UpdateStatus(request.Status, _session.UserId);
        }

        public async Task DeleteAsync(int id)
        {
            var taskItem = await GetValidatedTaskItem(id);

            await ValidateTaskItemOwnerExistenceAsync(taskItem.OwnerUserId);

            taskItem.Delete(_session.UserId);
        }

        private void ValidateRequest(PageRequest<TaskItemFilter> request)
        {
            if (request == null)
                throw new RequestValidationException(ApplicationErrors.RequestIsRequired);

            if (request.PageSize == _setting.MaxPageSize)
                throw new RequestValidationException(ApplicationErrors.ExceedPageSizeLimit(_setting.MaxPageSize));
        }

        private void ValidateRequest(int id)
        {
            if (id <= 0)
                throw new RequestValidationException(ApplicationErrors.InvalidValue("Id"));
        }

        private void EnsureUserCanAccessTaskItem(int? ownerUserId)
        {
            if (_session.UserRole == UserRole.User && ownerUserId != _session.UserId)
                throw new ForbiddenException(ApplicationErrors.AccessDenied);
        }

        private async Task<TaskItem> GetValidatedTaskItem(int taskItemId)
        {
            var taskItem = await _taskItemRepository.GetAsync(taskItem => taskItem.Id == taskItemId)
                ?? throw new NotFoundException(ApplicationErrors.TaskItemNotFound);

            EnsureUserCanAccessTaskItem(taskItem.OwnerUserId);

            return taskItem;
        }

        private async Task ValidateTaskItemOwnerExistenceAsync(int? taskItemOwnerId)
        {
            if (!taskItemOwnerId.HasValue || taskItemOwnerId.Value <= 0)
                return;

            var userExists = await _userRepository.AnyAsync(user => user.Id == taskItemOwnerId.Value);

            if (!userExists)
                throw new NotFoundException(ApplicationErrors.TaskItemOwnerDoesNotFound);
        }
    }
}
