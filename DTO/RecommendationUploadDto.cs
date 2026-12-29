using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DTO
{
    public class RecommendationUploadDto
    {
        [Required]
        public int BusinessId { get; set; }

        [Required]
        public int RecommenderId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Content { get; set; } = string.Empty;

        [Required]
        public DateOnly ExecutionDate { get; set; }

        [Range(4, 6)]
        public int Rating { get; set; }

        [Range(1, 10)]
        public int QualityScore { get; set; }

        [Range(1, 10)]
        public int AvailabilityScore { get; set; }

        [Range(1, 10)]
        public int PriceScore { get; set; }

        [Range(1, 10)]
        public int CourtesyScore { get; set; }

        [Range(1, 10)]
        public int ReliabilityScore { get; set; }

        public List<IFormFile>? Images { get; set; }
    }
}
