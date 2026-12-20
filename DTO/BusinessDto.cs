

namespace DTO
{
    public class BusinessDto
    {
        public int Id { get; set; }
        public string BusinessName {get; set;} =string.Empty;
        public string Description {get; set;} = string.Empty;
        public string Phone { get; set;} =string.Empty;
        public string Address { get; set;} =string.Empty;

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int UserId { get; set; }
        public string UserName { get; set; } public string UserDescription { get; set; }

        public List<RecommendationDto> Recommendations { get; set; } = new();

    }
}
