using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using webapi.Dtos;
using webapi.Models;
using webapi.Services;

namespace webapi.Jwt
{
    public class JwtUtils : IJwtUtils
    {

        private readonly IConfiguration _configuration;
        private readonly IUserService _userService;

        public JwtUtils(IConfiguration configuration, IUserService userService)
        {
            _configuration = configuration;
            _userService = userService;
        }
        public string GenerateToken(UserDto user)
        {

            var claims = new List<Claim>(){
                new Claim("Id", user?.Id.ToString() ?? ""),
                new Claim(JwtRegisteredClaimNames.NameId, user.Username),
                new Claim("Fullname", user?.Fullname ?? ""),
                new Claim("Role", user?.Role ?? ""),
                new Claim(JwtRegisteredClaimNames.Gender, user?.Gender.ToString() ?? ""),
                new Claim(JwtRegisteredClaimNames.Email, user?.Email)
            };
            var symetrickey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
            );
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddMinutes(10),
                SigningCredentials = new SigningCredentials(
                        symetrickey, SecurityAlgorithms.HmacSha256Signature
                    )
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public virtual async Task<UserDto> GetUserByToken(string token)
        {
           
            var handler = new JwtSecurityTokenHandler();
            var jwtSecurityToken = handler.ReadJwtToken(token);
            var idUser = jwtSecurityToken.Claims.First(claim => claim.Type == "Id").Value;
            var result = await _userService.GetByIdAsync(int.Parse(idUser));
                
            if(result != null)
            {
                return result;
            }

            return null;
        }


        public string ValidateToken(string token)
        {
            throw new NotImplementedException();
        }
    }
}
