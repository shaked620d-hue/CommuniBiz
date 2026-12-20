using DAL.Models;
using Microsoft.EntityFrameworkCore;


namespace DAL.Repositories
{
    public class BusinessRepository : IBusinessRepository
    {
        private readonly CommunityBizDbContext _context;


        public BusinessRepository(CommunityBizDbContext context)
        {
            _context = context;
        }


        public async Task<Business?> GetByIdAsync(int id)
        {
            return await _context.Businesses
                .Include(b => b.Category)
                .Include(b => b.User)
                .Include(b => b.Recommendations)
                .ThenInclude(r => r.Recommender)
                .Include(b => b.Recommendations)
                .ThenInclude(r => r.Images)
                .FirstOrDefaultAsync(b => b.Id == id);
  

      }




        public async Task<IEnumerable<Business>> GetAllAsync()
        {
            return await _context.Businesses
                .Include(b => b.Category)
                .Include(b => b.User)
                .Include(b => b.Recommendations)
                .ToListAsync();
        }


        public async Task<Business> AddAsync(Business business)
        {
            await _context.Businesses.AddAsync(business);
            await _context.SaveChangesAsync();
            return business;
        }


        public async Task UpdateAsync(Business business)
        {
            _context.Businesses.Update(business);
            await _context.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var business = await
                _context.Businesses.FindAsync(id);
            if (business != null)
            {
                _context.Businesses.Remove(business);
                await _context.SaveChangesAsync();
            }
        }


        public async Task<IEnumerable<Business>> GetByCategoryIdAsync(int categoryId)
        {


            return await _context.Businesses
                .Include(b => b.Category)
                .Include(b => b.User)
                .Include(b => b.Recommendations)
                .Where(b => b.CategoryId == categoryId)
                .ToListAsync();
        }




        public async Task<IEnumerable<Business>> GetByUserIdAsync(int userId)
        {
            return await _context.Businesses
                .Include(b => b.Category)
                .Include(b => b.Recommendations)
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }
        public async Task<IEnumerable<Business>> SearchByNameAsync(string name)
        {
            return await _context.Businesses
                .Include(b => b.Category)
                .Include(b => b.Recommendations)
                .Where(b => b.BusinessName.Contains(name))
                .ToListAsync();
        }
    }
}