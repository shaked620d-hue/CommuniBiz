using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CommunityBizDbContext : DbContext
    {
        public CommunityBizDbContext(DbContextOptions<CommunityBizDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Business> Businesses { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<RecommendationImage> RecommendationsImages { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Business>()
                .HasOne(b => b.User)
                .WithMany(u => u.Businesses)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // מניעת שגיאת Multiple Cascade Paths ב-SQL Server:
            modelBuilder.Entity<Recommendation>()
                .HasOne(r => r.Recommender)
                .WithMany(u => u.Recommendations)
                .HasForeignKey(r => r.RecommenderId)
                .OnDelete(DeleteBehavior.Restrict);

            // שמירת ה-Enum כמספר שלם (4, 5, 6) במסד הנתונים
            modelBuilder.Entity<Recommendation>()
                .Property(r => r.Rating)
                .HasConversion<int>();
        }
    }
}
