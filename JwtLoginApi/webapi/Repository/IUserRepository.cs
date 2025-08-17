using webapi.Dtos;
using webapi.Models;

namespace webapi.Repository
{
    public interface IUserRepository
    {
        Task<User> CreateUser(User user);
        Task<User> GetUser(LoginDto loginDto);
        Task<User> GetByUsername(string username);
        Task<User> GetByEnmail(string email);
        Task<User> GetById(int Id);
        Task<User> Update(int Id, User userDto);
    }
}
