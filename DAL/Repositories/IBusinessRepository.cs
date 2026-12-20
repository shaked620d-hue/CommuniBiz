using DAL.Models;


namespace DAL.Repositories
{
    public interface IBusinessRepository
    {
        Task<Business> GetByIdAsync(int id);
        Task<IEnumerable<Business>> GetAllAsync();
        Task<Business> AddAsync(Business business);
        Task UpdateAsync(Business business);
        Task DeleteAsync(int id);


        Task<IEnumerable<Business>> GetByCategoryIdAsync(int categoryId);
        Task<IEnumerable<Business>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Business>> SearchByNameAsync(string name);




    }
}