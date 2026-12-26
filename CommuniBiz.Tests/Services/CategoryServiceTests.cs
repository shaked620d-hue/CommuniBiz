using AutoMapper;
using BLL.Services;
using DAL.Models;
using DAL.Repositories;
using DTO;
using Moq;
using Xunit;

namespace CommuniBiz.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _mockRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CategoryService _service;

        public CategoryServiceTests()
        {
            _mockRepo = new Mock<ICategoryRepository>();
            _mockMapper = new Mock<IMapper>();
            _service = new CategoryService(_mockRepo.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetByIdAsync_WhenCategoryExists_ReturnsCategoryDto()
        {
            var category = new Category { Id = 1 };
            var categoryDto = new CategoryDto { Id = 1 };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
            _mockMapper.Setup(m => m.Map<CategoryDto>(category)).Returns(categoryDto);

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WhenCategoryDoesNotExist_ReturnsNull()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Category?)null);

            var result = await _service.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsListOfCategoryDtos()
        {
            var categories = new List<Category> { new Category { Id = 1 }, new Category { Id = 2 } };
            var categoryDtos = new List<CategoryDto> { new CategoryDto { Id = 1 }, new CategoryDto { Id = 2 } };

            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(categories);
            _mockMapper.Setup(m => m.Map<IEnumerable<CategoryDto>>(categories)).Returns(categoryDtos);

            var result = await _service.GetAllAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task AddAsync_ValidCategory_ReturnsCreatedCategoryDto()
        {
            var categoryDto = new CategoryDto { Id = 1 };
            var category = new Category { Id = 1 };

            _mockMapper.Setup(m => m.Map<Category>(categoryDto)).Returns(category);
            _mockRepo.Setup(r => r.AddAsync(category)).ReturnsAsync(category);
            _mockMapper.Setup(m => m.Map<CategoryDto>(category)).Returns(categoryDto);

            var result = await _service.AddAsync(categoryDto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            _mockRepo.Verify(r => r.AddAsync(category), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WhenCategoryExists_ReturnsTrue()
        {
            var categoryDto = new CategoryDto { Id = 1 };
            var existing = new Category { Id = 1 };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _mockRepo.Setup(r => r.UpdateAsync(existing)).Returns(Task.CompletedTask);

            var result = await _service.UpdateAsync(categoryDto);

            Assert.True(result);
            _mockMapper.Verify(m => m.Map(categoryDto, existing), Times.Once);
            _mockRepo.Verify(r => r.UpdateAsync(existing), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WhenCategoryDoesNotExist_ReturnsFalse()
        {
            var categoryDto = new CategoryDto { Id = 999 };
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Category?)null);

            var result = await _service.UpdateAsync(categoryDto);

            Assert.False(result);
            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Category>()), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_WhenCategoryExists_ReturnsTrue()
        {
            var existing = new Category { Id = 1 };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _mockRepo.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

            var result = await _service.DeleteAsync(1);

            Assert.True(result);
            _mockRepo.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WhenCategoryDoesNotExist_ReturnsFalse()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Category?)null);

            var result = await _service.DeleteAsync(999);

            Assert.False(result);
            _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }
    }
}
