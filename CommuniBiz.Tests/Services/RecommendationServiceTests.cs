using AutoMapper;
using BLL.Services;
using DAL.Repositories;
using Moq;
using Xunit;

namespace CommuniBiz.Tests.Services;

public class RecommendationServiceTests
{
    private readonly Mock<IRecommendationRepository> _repoMock;
    private readonly Mock<IRecommendationImageRepository> _imageRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly RecommendationService _service;

    public RecommendationServiceTests()
    {
        _repoMock = new Mock<IRecommendationRepository>();
        _imageRepoMock = new Mock<IRecommendationImageRepository>();
        _mapperMock = new Mock<IMapper>();
        _service = new RecommendationService(
            _repoMock.Object,
            _imageRepoMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        _repoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((DAL.Models.Recommendation?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.Null(result);
    }
}
