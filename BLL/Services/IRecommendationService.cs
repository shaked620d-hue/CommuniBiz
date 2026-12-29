using DTO;

namespace BLL.Services
{
    public interface IRecommendationService
    {
        Task<RecommendationDto?> GetByIdAsync(int id);
        Task<IEnumerable<RecommendationDto>> GetAllAsync();
        Task<IEnumerable<RecommendationDto>> GetByBusinessIdAsync(int businessId);
        Task<IEnumerable<RecommendationDto>> GetByRecommenderIdAsync(int recommenderId);
        Task<RecommendationDto> AddAsync(RecommendationPostDto dto);
        Task UpdateAsync(RecommendationUpdateDto dto);
        Task DeleteAsync(int id);
        Task<RecommendationDto?> AddImagesAsync(int recommendationId, IEnumerable<string> imagePaths);

    }
}
