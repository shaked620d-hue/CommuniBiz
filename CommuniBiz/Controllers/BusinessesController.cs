using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;


namespace CommuniBiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessesController : ControllerBase
    {
        private readonly IBusinessService _businessService;

        public BusinessesController(IBusinessService businessService)
        {
            _businessService = businessService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<BusinessDto>>> GetAll()
        {
            var businesses = await _businessService.GetAllAsync();
            return Ok(businesses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BusinessDto>> GetById(int id)
        {
            var business = await _businessService.GetByIdAsync(id);
            if (business == null) return NotFound();
            return Ok(business);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<BusinessDto>>> GetByCategoryId(int categoryId)
        {
            var businesses = await _businessService.GetByCategoryIdAsync(categoryId);
            return Ok(businesses);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<BusinessDto>>> GetByUser(int userId)
        {
            var businesses = await _businessService.GetByUserIdAsync(userId);
            return Ok(businesses);
        }

        // GET: api/Businesses/search?name=pizza
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<BusinessDto>>> Search([FromQuery] string name)
        {
            var businesses = await _businessService.SearchByNameAsync(name);
            return Ok(businesses);
        }

        [HttpPost]
        public async Task<ActionResult<BusinessDto>> Create([FromBody] BusinessPostDto businessPostDto)
        {
            var created = await _businessService.AddAsync(businessPostDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BusinessUpdateDto businessUpdateDto)
        {
            if (id != businessUpdateDto.Id) return BadRequest("ID mismatch.");

            var updated = await _businessService.UpdateAsync(businessUpdateDto);
            if (!updated) return NotFound();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _businessService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }

    }
}
