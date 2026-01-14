using BUCKET_API.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;

namespace BUCKET_API.INFRASTRUCTURE.Context
{
    public class DBContext: DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options) { }
        public DbSet<FileEntity> File { get; set; }
        public DbSet<FileType> FileType { get; set; }
        public DbSet<SystemEntity> FileSystem { get; set; }

    }
}
