using DTO;

namespace BLL.Services
{
    public interface ICategoryService
    {
        Task<CategoryDto?> GetByIdAsync(int  id);
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto> AddAsync(CategoryDto categoryDto);
        Task<bool> UpdateAsync(CategoryDto categoryDto);
        Task<bool> DeleteAsync(int id);
    }
}
