using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.API.Attributes;
using TaskManagementSystem.API.Common;
using TaskManagmentSystem.Application.Authorization;
using TaskManagmentSystem.Application.DTOs.Filters;
using TaskManagmentSystem.Application.DTOs.Requests;
using TaskManagmentSystem.Application.DTOs.Requests.User;
using TaskManagmentSystem.Application.DTOs.Response;
using TaskManagmentSystem.Application.Interfaces.Services;

namespace TaskManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseApiController<CreateUserRequest, UpdateUserRequest, PageRequest<UserFilter>, UserResponse, GetPageResponse<UserResponse>>
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }


        [HttpGet("{id}")]
        [RequiresPermission(Permissions.User_View)]
        public override async Task<ActionResult<Result<UserResponse>>> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);
           
            return Ok(Result<UserResponse>.Success(response));
        }
       
        [HttpPost("Page")]
        [RequiresPermission(Permissions.User_ViewPage)]
        public override async Task<ActionResult<Result<GetPageResponse<UserResponse>>>> GetAll([FromBody] PageRequest<UserFilter> request)
        {
            var response = await _service.GetPageAsync(request);
           
            return Ok(Result<GetPageResponse<UserResponse>>.Success(response));
        }

        [HttpPost]
        [RequiresPermission(Permissions.User_Create)]
        public override async Task<ActionResult<Result<int>>> Create(CreateUserRequest request)
        {
            var userId = await _service.CreateAsync(request);

            return Ok(Result<int>.Success(userId));
        }

        [HttpPut]
        [RequiresPermission(Permissions.User_Update)]
        public override async Task<ActionResult<Result<bool>>> Update(UpdateUserRequest request)
        {
            await _service.UpdateAsync(request);
            
            return Ok(Result<bool>.Success(true));
        }

        [HttpDelete("{id}")]
        [RequiresPermission(Permissions.User_Delete)]
        public override async Task<ActionResult<Result<bool>>> Delete(int id)
        {
            await _service.DeleteAsync(id);
            
            return Ok(Result<bool>.Success(true));
        }
    }
}
