using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.API.Common;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseApiController<TCreateRequest, TUpdateRequest, TGetAllRequest, TGetResponse, TGetAllResponse> : ControllerBase
    {
        [HttpGet("{id:int}")]
        public abstract Task<ActionResult<Result<TGetResponse>>> GetById(int id);

        [HttpGet]
        public abstract Task<ActionResult<Result<TGetAllResponse>>> GetAll([FromBody] TGetAllRequest request);

        [HttpPost]
        public abstract Task<ActionResult<Result<int>>> Create(TCreateRequest request);

        [HttpPut("{id:int}")]
        public abstract Task<ActionResult<Result<bool>>> Update(TUpdateRequest request);

        [HttpDelete("{id:int}")]
        public abstract Task<ActionResult<Result<bool>>> Delete(int id);
    }
}
