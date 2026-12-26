using AutoMapper;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;


namespace CommuniBiz.Tests.Services
{
    public class BusinessServiceTests
    {
        private readonly Mock<IBusinessRepository> _mockRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly BusinessService _service;

        public BusinessServiceTests()
        {
            _mockRepo = new Mock<IBusinessRepository>();
            _mockMapper = new Mock<IMapper>();
            _service = new BusinessService(_mockRepo.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetByIdAsync_WhenBusinessExists_ReturnsBusinessDTO()
        {
            var business = new Business { Id = 1, BusinessName = "Pizza Place" };
            var businessDto = new BusinessDto { Id = 1, BusinessName = "Pizza Place" };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(business);
            _mockMapper.Setup(m => m.Map<BusinessDto>(business)).Returns(businessDto);

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Pizza Place", result.BusinessName);
        }
        [Fact]
        public async Task GetByIdAsync_WhenBusinessDoesNotExist_ReturnsNull()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Business?)null);

            var result = await _service.GetByIdAsync(999);

            Assert.Null(result);
        }
        [Fact]
        public async Task GetAllAsync_ReturnsListOfBusinessDtos()
        {
            var businesses = new List<Business>
            {
                new Business { Id = 1, BusinessName = "Pizza Place" },
                new Business { Id = 2, BusinessName = "Coffee Shop" }
            };

            var businessDtos = new List<BusinessDto>

            {
                new BusinessDto { Id = 1, BusinessName = "Pizza Place" },
                new BusinessDto { Id = 2, BusinessName = "Coffee Shop" }
            };

            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(businesses);
            _mockMapper.Setup(m => m.Map<IEnumerable<BusinessDto>>(businesses)).Returns(businessDtos);

            var result = await _service.GetAllAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());

        }

        [Fact]
        public async Task AddAsync_ValidPostDto_ReturnsCreatedBusinessDto()
        {
            var postDto = new BusinessPostDto { BusinessName = "New Bakery" };
            var business = new Business { Id = 1, BusinessName = "New Bakery" };
            var expectedDto = new BusinessDto { Id = 1, BusinessName = "New Bakery" };

            _mockMapper.Setup(m => m.Map<Business>(postDto)).Returns(business);
            _mockRepo.Setup(r => r.AddAsync(business)).ReturnsAsync(business);
            _mockMapper.Setup(m => m.Map<BusinessDto>(business)).Returns(expectedDto);

            var result = await _service.AddAsync(postDto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("New Bakery", result.BusinessName);
            _mockRepo.Verify(r => r.AddAsync(business), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WhenBusinessExists_ReturnsTrueAndCallsUpdate()
        {
            var updateDto = new BusinessUpdateDto { Id = 1, BusinessName = "Updated Pizza" };
            var existing = new Business { Id = 1, BusinessName = "Pizza Place" };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _mockRepo.Setup(r => r.UpdateAsync(existing)).Returns(Task.CompletedTask);

            var result = await _service.UpdateAsync(updateDto);

            Assert.True(result);
            _mockMapper.Verify(m => m.Map(updateDto, existing), Times.Once);
            _mockRepo.Verify(r => r.UpdateAsync(existing), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WhenBusinessDoesNotExist_ReturnsFalse()
        {
            var updateDto = new BusinessUpdateDto { Id = 999, BusinessName = "Ghost" };
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Business?)null);

            var result = await _service.UpdateAsync(updateDto);

            Assert.False(result);
            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Business>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_WhenBusinessDoesNotExist_ReturnsFalse()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Business?)null);

            var result = await _service.DeleteAsync(999);

            Assert.False(result);
            _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_WhenBusinessExists_ReturnsTrueAndCallsDelete()
        {
            var existing = new Business { Id = 1, BusinessName = "Old Shop" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _mockRepo.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

            var result = await _service.DeleteAsync(1);

            Assert.True(result);
            _mockRepo.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task GetByCategoryIdAsync_ReturnsMatchingBusinesses()
        {
            var businesses = new List<Business> { new Business { Id = 1, BusinessName = "Pizza" } };
            var dtos = new List<BusinessDto> { new BusinessDto { Id = 1, BusinessName = "Pizza" } };

            _mockRepo.Setup(r => r.GetByCategoryIdAsync(5)).ReturnsAsync(businesses);
            _mockMapper.Setup(m => m.Map<IEnumerable<BusinessDto>>(businesses)).Returns(dtos);

            var result = await _service.GetByCategoryIdAsync(5);

            Assert.Single(result);
        }

        [Fact]
        public async Task GetByUserIdAsync_ReturnsMatchingBusinesses()
        {
            var businesses = new List<Business> { new Business { Id = 1, BusinessName = "My Shop" } };
            var dtos = new List<BusinessDto> { new BusinessDto { Id = 1, BusinessName = "My Shop" } };

            _mockRepo.Setup(r => r.GetByUserIdAsync(10)).ReturnsAsync(businesses);
            _mockMapper.Setup(m => m.Map<IEnumerable<BusinessDto>>(businesses)).Returns(dtos);

            var result = await _service.GetByUserIdAsync(10);

            Assert.Single(result);
        }

        [Fact]
        public async Task SearchByNameAsync_ReturnsMatchingBusinesses()
        {
            var businesses = new List<Business> { new Business { Id = 1, BusinessName = "Pizza Hut" } };
            var dtos = new List<BusinessDto> { new BusinessDto { Id = 1, BusinessName = "Pizza Hut" } };

            _mockRepo.Setup(r => r.SearchByNameAsync("pizza")).ReturnsAsync(businesses);
            _mockMapper.Setup(m => m.Map<IEnumerable<BusinessDto>>(businesses)).Returns(dtos);

            var result = await _service.SearchByNameAsync("pizza");

            Assert.Single(result);
        }
    }
}