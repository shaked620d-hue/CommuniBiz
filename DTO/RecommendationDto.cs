
namespace DTO
{
    public class RecommendationDto
    {
        public int Id { get; set; }
        public int BusinessId { get; set; }
        public string BusinessName { get; set; }

        public int RecommenderId { get; set; } 
        public string RecommendationName { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
        public DateOnly ExecutionDate { get; set; }
        public DateTime RecommendationDate { get; set; }

        public int Rating { get; set; }
        public int QualityScore { get; set; }
        public int AvailabilityScore { get; set; }
        public int PriceScore { get; set; }
        public int CourtesyScore { get; set; }
        public int ReliabilityScore { get; set; }

        public List<RecommendationImageDto> Images { get; set; }
        

    }
}
