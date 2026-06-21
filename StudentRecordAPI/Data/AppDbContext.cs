using Microsoft.EntityFrameworkCore;
using StudentRecordAPI.Model;

namespace StudentRecordAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> Options) : base(Options)
        {

        }

        public DbSet<Student> Students { get; set; }
    }
}
