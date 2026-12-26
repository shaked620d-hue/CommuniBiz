using DTO;

namespace BLL.Services
{
    public interface IUserService
    {
        Task<UserDto?> GetByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByEmailAsync(string email);
        Task<UserDto> RegisterAsync(UserRegisterDto dto);
        Task<UserDto?> LoginAsync(UserLoginDto dto);
        Task UpdateAsync(UserUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
