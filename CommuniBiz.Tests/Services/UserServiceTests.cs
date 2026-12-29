using AutoMapper;
using BLL.Services;
using DAL.Repositories;
using Moq;
using Xunit;

namespace CommuniBiz.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _repoMock = new Mock<IUserRepository>();
        _mapperMock = new Mock<IMapper>();
        _service = new UserService(_repoMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        _repoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((DAL.Models.User?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.Null(result);
    }
}
