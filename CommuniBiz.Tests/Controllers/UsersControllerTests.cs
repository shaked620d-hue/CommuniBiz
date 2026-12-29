using BLL.Services;
using CommuniBiz.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CommuniBiz.Tests.Controllers;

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
    public async Task GetById_WhenNotFound_ReturnsNotFound()
    {
        _serviceMock
            .Setup(s => s.GetByIdAsync(999))
            .ReturnsAsync((DTO.UserDto?)null);

        var result = await _controller.GetById(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
