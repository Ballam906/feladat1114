using Microsoft.EntityFrameworkCore;

namespace feladat1114.DTO
{
    public class BloggerDBContext : DbContext
    {
        public BloggerDBContext(DbContextOptions<BloggerDBContext> options) : base(options) { }

        public DbSet<Blogger> Bloggers { get; set; }
    }
}
