using Microsoft.EntityFrameworkCore;

namespace MICROAPI.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Session> Sessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Users");
        }
        protected AuthDbContext()
        {
        }
    }

    // user model

    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;    

        public string PasswordHash { get; set; } = string.Empty;    

        public string Email { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; }  


    }

    // session model, with user navigation

    public class Session
    {
        public string SessionId { get; set; } = string.Empty;

        public string UserId { get; set; } 

        public DateTime CreatedDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; }  

        public string? IPAddress { get; set; }

        public string? UserAgent { get; set; }  

        // navigation property to user

        public virtual User User { get; set; }
    }
}
