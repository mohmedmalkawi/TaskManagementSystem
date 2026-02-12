using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.API.Attributes;
using TaskManagementSystem.API.Common;
using TaskManagmentSystem.Application.Authorization;
using TaskManagmentSystem.Application.DTOs.Filters;
using TaskManagmentSystem.Application.DTOs.Requests;
using TaskManagmentSystem.Application.DTOs.Requests.TaskItem;
using TaskManagmentSystem.Application.DTOs.Response;
using TaskManagmentSystem.Application.Interfaces.Services;

namespace TaskManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : BaseApiController<CreateTaskItemRequest, UpdateTaskItemRequest, PageRequest<TaskItemFilter>, TaskItemResponse, GetPageResponse<TaskItemResponse>>
    {
        private readonly ITaskItemService _workItemService;

        public TaskController(ITaskItemService workItemService)
        {
            _workItemService = workItemService;
        }


        [HttpGet("{id}")]
        [RequiresPermission(Permissions.TaskItem_View)]
        public override async Task<ActionResult<Result<TaskItemResponse>>> GetById(int id)
        {
            var response = await _workItemService.GetByIdAsync(id);
            
            return Ok(Result<TaskItemResponse>.Success(response));
        }

        [HttpGet("Page")]
        [RequiresPermission(Permissions.TaskItem_ViewPage)]
        public override async Task<ActionResult<Result<GetPageResponse<TaskItemResponse>>>> GetAll([FromBody] PageRequest<TaskItemFilter> request)
        {
            var response = await _workItemService.GetPageAsync(request);

            return Ok(Result<GetPageResponse<TaskItemResponse>>.Success(response));
        }
        
        [HttpPost]
        [RequiresPermission(Permissions.TaskItem_Create)]
        public override async Task<ActionResult<Result<int>>> Create(CreateTaskItemRequest request)
        {
            var workItemId = await _workItemService.CreateAsync(request);

            return Ok(Result<int>.Success(workItemId));
        }

        
        [HttpPut]
        [RequiresPermission(Permissions.TaskItem_Update)]
        public override async Task<ActionResult<Result<bool>>> Update(UpdateTaskItemRequest request)
        {
            await _workItemService.UpdateAsync(request);
           
            return Ok(Result<bool>.Success(true));
        }

        
        [HttpDelete("{id}")]
        [RequiresPermission(Permissions.TaskItem_Delete)]
        public override async Task<ActionResult<Result<bool>>> Delete(int id)
        {
            await _workItemService.DeleteAsync(id);

            return Ok(Result<bool>.Success(true));
        }

        [HttpPatch("{id}/status")]
        [RequiresPermission(Permissions.TaskItem_UpdateStatus)]
        public async Task<IActionResult> UpdateStatus(UpdateTaskItemStatusRequest request)
        {
            await _workItemService.UpdateStatusAsync(request);
            
            return Ok(Result<bool>.Success(true));
        }
    }
}
