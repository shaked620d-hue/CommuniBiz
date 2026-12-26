using BLL.Services;
using CommuniBiz.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CommuniBiz.Tests.Controllers
{
    public class BusinessesControllerTests
    {
        private readonly Mock<IBusinessService> _mockService;
        private readonly BusinessesController _controller;

        public BusinessesControllerTests()
        {
            _mockService = new Mock<IBusinessService>();
            _controller = new BusinessesController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithListOfBusinesses()
        {
            var businesses = new List<BusinessDto>
            {
                new BusinessDto { Id = 1, BusinessName = "Pizza Place" },
                new BusinessDto { Id = 2, BusinessName = "Coffee Shop" }
            };
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(businesses);

            var actionResult = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<BusinessDto>>(okResult.Value);
            Assert.Equal(2, returnValue.Count());
        }

        [Fact]
        public async Task GetById_WhenBusinessExists_ReturnsOkWithBusiness()
        {
            var dto = new BusinessDto { Id = 1, BusinessName = "Pizza Place" };
            _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

            var actionResult = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<BusinessDto>(okResult.Value);
            Assert.Equal(1, returnValue.Id);
        }

        [Fact]
        public async Task GetById_WhenBusinessDoesNotExist_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetByIdAsync(999)).ReturnsAsync((BusinessDto?)null);

            var actionResult = await _controller.GetById(999);

            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public async Task GetByCategoryId_ReturnsOkWithList()
        {
            var businesses = new List<BusinessDto> { new BusinessDto { Id = 1, BusinessName = "Pizza" } };
            _mockService.Setup(s => s.GetByCategoryIdAsync(5)).ReturnsAsync(businesses);

            var actionResult = await _controller.GetByCategoryId(5);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<BusinessDto>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public async Task GetByUser_ReturnsOkWithList()
        {
            var businesses = new List<BusinessDto> { new BusinessDto { Id = 1, BusinessName = "My Shop" } };
            _mockService.Setup(s => s.GetByUserIdAsync(10)).ReturnsAsync(businesses);

            var actionResult = await _controller.GetByUser(10);

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<BusinessDto>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public async Task Search_ReturnsOkWithMatchingList()
        {
            var businesses = new List<BusinessDto> { new BusinessDto { Id = 1, BusinessName = "Pizza" } };
            _mockService.Setup(s => s.SearchByNameAsync("pizza")).ReturnsAsync(businesses);

            var actionResult = await _controller.Search("pizza");

            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<BusinessDto>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public async Task Create_ValidDto_ReturnsCreatedAtAction()
        {
            var postDto = new BusinessPostDto { BusinessName = "New Shop" };
            var createdDto = new BusinessDto { Id = 5, BusinessName = "New Shop" };
            _mockService.Setup(s => s.AddAsync(postDto)).ReturnsAsync(createdDto);

            var actionResult = await _controller.Create(postDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            Assert.Equal(nameof(_controller.GetById), createdResult.ActionName);
            var returnValue = Assert.IsType<BusinessDto>(createdResult.Value);
            Assert.Equal(5, returnValue.Id);
        }

        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            var updateDto = new BusinessUpdateDto { Id = 2, BusinessName = "Shop" };

            var result = await _controller.Update(1, updateDto);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Update_WhenNotFound_ReturnsNotFound()
        {
            var updateDto = new BusinessUpdateDto { Id = 999, BusinessName = "Shop" };
            _mockService.Setup(s => s.UpdateAsync(updateDto)).ReturnsAsync(false);

            var result = await _controller.Update(999, updateDto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_WhenSuccess_ReturnsNoContent()
        {
            var updateDto = new BusinessUpdateDto { Id = 1, BusinessName = "Updated" };
            _mockService.Setup(s => s.UpdateAsync(updateDto)).ReturnsAsync(true);

            var result = await _controller.Update(1, updateDto);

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
