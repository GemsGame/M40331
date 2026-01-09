using M40331.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace M40331.UI
{
    public class AppTempContext : DbContext
    {

        public AppTempContext(DbContextOptions<AppTempContext> opt): base(opt)
        {

        }


        public DbSet<Hero> heroes {  get; set; }
        public DbSet<Power> powers { get; set;}
    }
}
