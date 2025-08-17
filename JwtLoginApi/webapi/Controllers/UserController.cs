using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using webapi.Dtos;
using webapi.Jwt;
using webapi.Services;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtUtils _jwtUtils; 
        private readonly ILogger<UserController> _logger;
        public UserController(IUserService userService, IJwtUtils jwtUtils, ILogger<UserController> logger)
        {
            _userService = userService;
            _jwtUtils = jwtUtils;
            _logger = logger;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]LoginDto loginDto)
        {
            if (loginDto == null)
            {
                _logger.LogError("User invalid");
                return BadRequest();
            }
            try
            {
                var result = await _userService.GetUserAsync(loginDto);

                if (result == null)
                {
                    _logger.LogError("User not found");
                    return NotFound();
                }

                var token = _jwtUtils.GenerateToken(result);
                _logger.LogInformation("Login Successfully");
                return Ok(token);

            }catch(Exception ex)
            {
                _logger.LogError("Error" + ex.ToString());
                return BadRequest(ex.ToString());
            }
        }
        [HttpGet("getUserByToken")]
        public async Task<IActionResult> GetUserByToken()
        {
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var user = _jwtUtils.GetUserByToken(token);
                _logger.LogInformation("Get User By Token Successfully");
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error" + ex.ToString());
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] UserDto userDto)
        {
            if (userDto == null)
            {
                return BadRequest();
            }
            try
            {
                var user = await _userService.GetByUsernameAsync(userDto.Username);
                if(user != null) {
                    _logger.LogError("Error : Username already exists ");
                    return BadRequest();
                }

                var user_Email = await _userService.GetByEmailAsync(userDto.Email);
                if (user_Email != null)
                {
                    _logger.LogError("Error : Email already exists ");
                    return BadRequest();
                }
                var result = await _userService.CreateAsync(userDto);
                _logger.LogInformation("Register Successfully");
                return Ok(result);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("change-profile")]
        public async Task<IActionResult> ChangeProfile([FromBody] UserDto userDto)
        {
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var user = _jwtUtils.GetUserByToken(token);

                //update
                 var result = await _userService.UpdateAsync(user.Result.Id, userDto);
                _logger.LogInformation("Update Successfully");
                return Ok(result);
            }catch (Exception ex)
            {
                _logger.LogError("Change profie error" + ex.ToString());
                return BadRequest(ex.ToString());
            }

        }
    }
}
