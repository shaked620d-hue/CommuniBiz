using BLL.Services;
using CommuniBiz.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CommuniBiz.Tests.Controllers
{
    public class CategoriesControllerTests
    {
        private readonly Mock<ICategoryService> _mockService;
        private readonly CategoriesController _controller;

        public CategoriesControllerTests()
        {
            _mockService = new Mock<ICategoryService>();
            _controller = new CategoriesController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithListOfCategories()
        {
            var categories = new List<CategoryDto>
            {
                new CategoryDto { Id = 1 },
                new CategoryDto { Id = 2 }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(categories);

            var actionResult = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<CategoryDto>>(okResult.Value);
            Assert.Equal(2, returnValue.Count());
        }

        [Fact]
        public async Task GetById_WhenCategoryExists_ReturnsOkWithCategory()
        {
            var dto = new CategoryDto { Id = 1 };
            _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

            var actionResult = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<CategoryDto>(okResult.Value);
            Assert.Equal(1, returnValue.Id);
        }

        [Fact]
        public async Task GetById_WhenCategoryDoesNotExist_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((CategoryDto?)null);

            var actionResult = await _controller.GetById(999);

            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public async Task Create_ValidDto_ReturnsCreatedAtAction()
        {
            var dto = new CategoryDto { Id = 3 };
            _mockService.Setup(s => s.AddAsync(dto)).ReturnsAsync(dto);

            var actionResult = await _controller.Create(dto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            Assert.Equal(nameof(_controller.GetById), createdResult.ActionName);
            var returnValue = Assert.IsType<CategoryDto>(createdResult.Value);
            Assert.Equal(3, returnValue.Id);
        }

        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            var dto = new CategoryDto { Id = 2 };

            var result = await _controller.Update(1, dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Update_WhenNotFound_ReturnsNotFound()
        {
            var dto = new CategoryDto { Id = 999 };
            _mockService.Setup(s => s.UpdateAsync(dto)).ReturnsAsync(false);

            var result = await _controller.Update(999, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_WhenSuccess_ReturnsNoContent()
        {
            var dto = new CategoryDto { Id = 1 };
            _mockService.Setup(s => s.UpdateAsync(dto)).ReturnsAsync(true);

            var result = await _controller.Update(1, dto);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_WhenNotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.DeleteAsync(999)).ReturnsAsync(false);

            var result = await _controller.Delete(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_WhenSuccess_ReturnsNoContent()
        {
            _mockService.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}
