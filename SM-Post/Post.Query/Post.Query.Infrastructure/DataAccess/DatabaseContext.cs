using Microsoft.EntityFrameworkCore;
using Post.Query.Domain.Entities;

namespace Post.Query.Infrastructure.DataAccess
{
    public class DatabaseContext : DbContext
    {
        // Constructor này nhận vào các tùy chọn cấu hình DB từ bên ngoài.
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }

        // Khai báo các DbSet, mỗi DbSet đại diện cho một bảng trong database.
        public DbSet<PostEntity> Posts { get; set; }
        public DbSet<CommentEntity> Comments { get; set; }
    }
}
