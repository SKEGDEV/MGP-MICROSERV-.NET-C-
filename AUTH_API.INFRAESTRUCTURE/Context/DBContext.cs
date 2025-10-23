using AUTH_API.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;

namespace AUTH_API.INFRAESTRUCTURE.Context
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options){}
        public DbSet<User> User => Set<User>();
        public DbSet<UserStatus> UserStatus => Set<UserStatus>();
        public DbSet<RestoreCode> RestoreCode => Set<RestoreCode>();
        public DbSet<Token> Token => Set<Token>();
        public DbSet<Session> Session => Set<Session>();
        public DbSet<ClientSSO> ClientSSO => Set<ClientSSO>();
    }
}
