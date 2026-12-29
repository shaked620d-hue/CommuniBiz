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
        private readonly IWebHostEnvironment _environment;

        public RecommendationsController(IRecommendationService service, IWebHostEnvironment environment)
        {
            _service = service;
            _environment = environment;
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

        [HttpPost("with-images")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<RecommendationDto>> CreateWithImages([FromForm] RecommendationUploadDto dto)
        {
            var paths = new List<string>();
            if (dto.Images != null)
            {
                var folder = Path.Combine(
                    _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
                    "images");
                Directory.CreateDirectory(folder);

                foreach (var file in dto.Images)
                {
                    if (file.Length == 0) continue;
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var fullPath = Path.Combine(folder, fileName);
                    await using var stream = new FileStream(fullPath, FileMode.Create);
                    await file.CopyToAsync(stream);
                    paths.Add($"/images/{fileName}");
                }
            }

            var postDto = new RecommendationPostDto
            {
                BusinessId = dto.BusinessId,
                RecommenderId = dto.RecommenderId,
                Content = dto.Content,
                ExecutionDate = dto.ExecutionDate,
                Rating = dto.Rating,
                QualityScore = dto.QualityScore,
                AvailabilityScore = dto.AvailabilityScore,
                PriceScore = dto.PriceScore,
                CourtesyScore = dto.CourtesyScore,
                ReliabilityScore = dto.ReliabilityScore,
                ImagePaths = paths
            };

            var created = await _service.AddAsync(postDto);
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
