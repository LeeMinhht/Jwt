using webapi.Dtos;
using webapi.Models;

namespace webapi.Jwt
{
    public interface IJwtUtils
    {
        string GenerateToken(UserDto userdto);
        string ValidateToken(string token);

        Task<UserDto> GetUserByToken(string token);

    }
}
