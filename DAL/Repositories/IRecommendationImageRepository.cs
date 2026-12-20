using DAL.Models;

namespace DAL.Repositories
{
    public interface IRecommendationImageRepository
    {
        Task<RecommendationImage?> GetByIdAsync(int id);
        Task<IEnumerable<RecommendationImage>> GetAllAsync();
        Task<RecommendationImage> AddAsync(RecommendationImage image);
        Task UpdateAsync(RecommendationImage image);
        Task DeleteAsync(int id);

        Task<IEnumerable<RecommendationImage>> GetByRecommendationIdAsync(int recommendationId);
    }
}