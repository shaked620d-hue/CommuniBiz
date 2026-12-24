using DTO;

namespace BLL.Services
{
    public interface IBusinessService
    {
        Task<BusinessDto?> GetByIdAsync(int id);
        Task<IEnumerable<BusinessDto>> GetAllAsync();
        Task<BusinessDto> AddAsync(BusinessPostDto businessPostDto);
        Task<bool> UpdateAsync(BusinessUpdateDto businessUpdateDto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<BusinessDto>> GetByCategoryIdAsync(int categoryId);
        Task<IEnumerable<BusinessDto>> GetByUserIdAsync(int userId);
        Task<IEnumerable<BusinessDto>> SearchByNameAsync(string name);
    }
}
