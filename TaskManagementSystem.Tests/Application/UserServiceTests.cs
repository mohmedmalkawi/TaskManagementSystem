using Microsoft.Extensions.Options;
using Moq;
using System.Linq.Expressions;
using TaskManagmentSystem.Application.DTOs.Response;
using TaskManagmentSystem.Application.Exceptions;
using TaskManagmentSystem.Application.Interfaces;
using TaskManagmentSystem.Application.Interfaces.Repositories;
using TaskManagmentSystem.Application.Services;
using TaskManagmentSystem.Application.Settings;
using TaskManagmentSystem.Domain.Entities;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagementSystem.Tests.Application
{
    public class UserServiceTests
    {
        private readonly Mock<IRepository<User>> _repoMock = new();
        private readonly Mock<IUserSession> _sessionMock = new();
        private readonly UserService _service;

        public UserServiceTests()
        {
            var settings = Options.Create(new ApplicationSettings());
            _service = new UserService(settings, _sessionMock.Object, _repoMock.Object);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsUser_WhenExists()
        {
            var user = new User("Mohammad", "Mohammad@test.com", UserRole.Admin);
            _repoMock.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>(),
                                            It.IsAny<Expression<Func<User, UserResponse>>>()))
                     .ReturnsAsync(new UserResponse { Id = 1, Name = "Mohammad" });

            var result = await _service.GetByIdAsync(1);

            Assert.Equal("Mohammad", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ThrowsNotFound_WhenMissing()
        {
            _repoMock.Setup(x => x.GetAsync(It.IsAny<Expression<Func<User, bool>>>(),
                                            It.IsAny<Expression<Func<User, UserResponse>>>()))
                     .ReturnsAsync((UserResponse?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(1));
        }
    }
}
