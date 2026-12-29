using BLL.Services;
using CommuniBiz.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CommuniBiz.Tests.Controllers;

public class RecommendationsControllerTests
{
    private readonly Mock<IRecommendationService> _serviceMock;
    private readonly Mock<IWebHostEnvironment> _environmentMock;
    private readonly RecommendationsController _controller;

    public RecommendationsControllerTests()
    {
        _serviceMock = new Mock<IRecommendationService>();
        _environmentMock = new Mock<IWebHostEnvironment>();
        _controller = new RecommendationsController(_serviceMock.Object, _environmentMock.Object);
    }

    [Fact]
    public async Task GetById_WhenNotFound_ReturnsNotFound()
    {
        _serviceMock
            .Setup(s => s.GetByIdAsync(999))
            .ReturnsAsync((DTO.RecommendationDto?)null);

        var result = await _controller.GetById(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
