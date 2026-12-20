using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class RecommendationRepository : IRecommendationRepository
    {
        private readonly CommunityBizDbContext _context;

        public RecommendationRepository(CommunityBizDbContext context)
        {
            _context = context;
        }

        public async Task<Recommendation?> GetByIdAsync(int id)
        {
            return await _context.Recommendations
                .Include(r => r.Business)
                .Include(r => r.Recommender)
                .Include(r => r.Images)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Recommendation>> GetAllAsync()
        {
            return await _context.Recommendations
                .Include(r => r.Business)
                .Include(r => r.Recommender)
                .Include(r => r.Images)
                .ToListAsync();
        }

        public async Task<Recommendation> AddAsync(Recommendation recommendation)
        {
            await _context.Recommendations.AddAsync(recommendation);
            await _context.SaveChangesAsync();
            return recommendation;
        }

        public async Task UpdateAsync(Recommendation recommendation)
        {
            _context.Recommendations.Update(recommendation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var recommendation = await _context.Recommendations.FindAsync(id);
            if (recommendation != null)
            {
                _context.Recommendations.Remove(recommendation);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Recommendation>> GetByBusinessIdAsync(int businessId)
        {
            return await _context.Recommendations
                .Include(r => r.Recommender)
                .Include(r => r.Images)
                .Where(r => r.BusinessId == businessId)
                .OrderByDescending(r => r.RecommendationDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Recommendation>> GetByRecommenderIdAsync(int recommenderId)
        {
            return await _context.Recommendations
                .Include(r => r.Business)
                .Include(r => r.Images)
                .Where(r => r.RecommenderId == recommenderId)
                .OrderByDescending(r => r.RecommendationDate)
                .ToListAsync();
        }
    }
}