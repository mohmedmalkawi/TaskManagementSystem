using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManagementSystem.API.Common;
using TaskManagementSystem.API.Controllers;
using TaskManagmentSystem.Application.DTOs.Response;
using TaskManagmentSystem.Application.Interfaces.Services;

namespace TaskManagementSystem.Tests.API
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService> _serviceMock;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _serviceMock = new Mock<IUserService>();
            _controller = new UsersController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetById_ReturnsOk_WithUser()
        {
            var user = new UserResponse { Id = 1, Name = "Mohammad", Email = "Mohammad@test.com" };
            _serviceMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(user);

            var result = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<Result<UserResponse>>(okResult.Value);
            Assert.True(value.IsSuccess);
            Assert.Equal(1, value.Response!.Id);
        }
    }
}
