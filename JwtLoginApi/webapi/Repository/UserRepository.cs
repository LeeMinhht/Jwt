using AutoMapper;
using webapi.Context;
using webapi.Dtos;
using webapi.Models;

namespace webapi.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly MyDbContext _context;
        public UserRepository(MyDbContext context,IMapper mapper)
        {
            _context = context;
        }
        public virtual async Task<User> CreateUser(User user)
        {
             var data = await _context.Users.AddAsync(user);
             _context.SaveChanges();
            return data.Entity;
        }

        public virtual async Task<User> GetByEnmail(string email)
        {
            var result = _context.Users.Where(x => x.Email == email).FirstOrDefault();
            return result;
        }

        public virtual async Task<User> GetById(int Id)
        {
            var result =  _context.Users.SingleOrDefault(x => x.Id == Id);
            return result;
        }

        public virtual async Task<User> GetByUsername(string username)
        {
            var result = _context.Users.Where(x => x.Username == username).FirstOrDefault();
            return result;
        }

        public virtual async Task<User> GetUser(LoginDto userDto)
        {
            var result = _context.Users.Where(x => x.Username == userDto.Username
            && x.Password == userDto.Password).FirstOrDefault();
            return result;
        }

        public virtual async Task<User> Update(int Id, User user)
        {
            var result = _context.Users.SingleOrDefault(x => x.Id == Id);

            if(result != null)
            {
                result.Fullname = user.Fullname;
                result.Email = user.Email;
                result.Password = user.Password;
            }
             _context.SaveChanges();
            return result;

        }
    }
}
