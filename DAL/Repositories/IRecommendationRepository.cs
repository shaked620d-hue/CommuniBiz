using DAL.Models;

namespace DAL.Repositories
{
    public interface IRecommendationRepository
    {
        Task<Recommendation?> GetByIdAsync(int id);
        Task<IEnumerable<Recommendation>> GetAllAsync();
        Task<Recommendation> AddAsync(Recommendation recommendation);
        Task UpdateAsync(Recommendation recommendation);
        Task DeleteAsync(int id);

        Task<IEnumerable<Recommendation>> GetByBusinessIdAsync(int businessId);
        Task<IEnumerable<Recommendation>> GetByRecommenderIdAsync(int recommenderId);
    }
}