using Microsoft.EntityFrameworkCore;
using webapi.Models;

namespace webapi.Context
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
