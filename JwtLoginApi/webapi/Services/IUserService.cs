using webapi.Dtos;

namespace webapi.Services
{
    public interface IUserService
    {
        Task<UserDto> CreateAsync(UserDto user);
        Task<UserDto> GetUserAsync(LoginDto loginDto);
        Task<UserDto> GetByIdAsync(int id);
        Task<UserDto> GetByUsernameAsync(string username);
        Task<UserDto> GetByEmailAsync(string email);
        Task<UserDto> UpdateAsync(int id, UserDto user);
    }
}
