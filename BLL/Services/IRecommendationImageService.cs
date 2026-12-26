using DTO;

namespace BLL.Services
{
    public interface IRecommendationImageService
    {
        Task<RecommendationImageDto?> GetByIdAsync(int id);
        Task<IEnumerable<RecommendationImageDto>> GetAllAsync();
        Task<IEnumerable<RecommendationImageDto>> GetByRecommendationIdAsync(int recommendationId);
        Task<RecommendationImageDto> AddAsync(RecommendationImageDto dto);
        Task UpdateAsync(RecommendationImageDto dto);
        Task DeleteAsync(int id);
    }
}