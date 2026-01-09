using M40331.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace M40331.Api.Data
{
    public class AppDbContext: DbContext
    {  





        public AppDbContext(DbContextOptions<AppDbContext> opt): base(opt)
        {

        }

        public DbSet<Hero> heroes { get; set; }

        public DbSet<Power> powers { get; set; }




           
    }
}
