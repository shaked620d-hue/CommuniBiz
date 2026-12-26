using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace CommuniBiz.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationsController : ControllerBase
    {
        private readonly IRecommendationService _service;

        public RecommendationsController(IRecommendationService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecommendationDto>>> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RecommendationDto>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpGet("business/{businessId:int}")]
        public async Task<ActionResult<IEnumerable<RecommendationDto>>> GetByBusiness(int businessId)
        {
            var items = await _service.GetByBusinessIdAsync(businessId);
            return Ok(items);
        }

        [HttpGet("recommender/{recommenderId:int}")]
        public async Task<ActionResult<IEnumerable<RecommendationDto>>> GetByRecommender(int recommenderId)
        {
            var items = await _service.GetByRecommenderIdAsync(recommenderId);
            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult<RecommendationDto>> Create([FromBody] RecommendationPostDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] RecommendationUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest("Id mismatch.");

            try
            {
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}