using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using webapi.Dtos;
using webapi.Models;
using webapi.Repository;

namespace webapi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;
        public UserService(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public virtual async Task<UserDto> CreateAsync(UserDto userDto)
        {

            User data = _mapper.Map<User>(userDto);
            var result = await _repository.CreateUser(data);
            return _mapper.Map<UserDto>(result);

        }

        public virtual async Task<UserDto> GetUserAsync(LoginDto loginDto)
        {
            var entity = await _repository.GetUser(loginDto);
            var result = _mapper.Map<UserDto>(entity);
            return result;
        }

        public async Task<UserDto> GetByIdAsync(int Id)
        {
            var result = await _repository.GetById(Id);
            return _mapper.Map<UserDto>(result);
        }

        public virtual async Task<UserDto> UpdateAsync(int id, UserDto user)
        {
            var data = _mapper.Map<User>(user);
            var result = await _repository.Update(id, data);

            return _mapper.Map<UserDto>(result);
        }

        public virtual async Task<UserDto> GetByUsernameAsync(string username)
        {
            var result = await _repository.GetByUsername(username);

            return _mapper.Map<UserDto>(result);
            
        }

        public virtual async Task<UserDto> GetByEmailAsync(string email)
        {
            var result = await _repository.GetByEnmail(email);

            return _mapper.Map<UserDto>(result);
        }
    }
}
