using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class RecommendationImageRepository : IRecommendationImageRepository
    {
        private readonly CommunityBizDbContext _context;

        public RecommendationImageRepository(CommunityBizDbContext context)
        {
            _context = context;
        }

        public async Task<RecommendationImage?> GetByIdAsync(int id)
        {
            return await _context.RecommendationsImages
                .Include(ri => ri.Recommendation)
                .FirstOrDefaultAsync(ri => ri.Id == id);
        }

        public async Task<IEnumerable<RecommendationImage>> GetAllAsync()
        {
            return await _context.RecommendationsImages
                .ToListAsync();
        }

        public async Task<RecommendationImage> AddAsync(RecommendationImage image)
        {
            await _context.RecommendationsImages.AddAsync(image);
            await _context.SaveChangesAsync();
            return image;
        }

        public async Task UpdateAsync(RecommendationImage image)
        {
            _context.RecommendationsImages.Update(image);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var image = await _context.RecommendationsImages.FindAsync(id);
            if (image != null)
            {
                _context.RecommendationsImages.Remove(image);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<RecommendationImage>> GetByRecommendationIdAsync(int recommendationId)
        {
            return await _context.RecommendationsImages
                .Where(ri => ri.RecommendationId == recommendationId)
                .ToListAsync();
        }
    }
}