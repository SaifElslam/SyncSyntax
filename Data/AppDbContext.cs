using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SyncSyntax.Models;

namespace SyncSyntax.Data
{
    public class AppDbContext :IdentityDbContext
    {
        public AppDbContext(DbContextOptions <AppDbContext> options) : base(options)
        {

        }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Technology", Description="ss" },
                new Category { Id = 2, Name = "Health", Description="mm" },
                new Category { Id = 3, Name = "Lifestyle", Description="aa" }
            );
           modelBuilder.Entity<Post>( ).HasData(
               new Post { Id = 1, Title = "The Future of AI", Content = "Artificial Intelligence is transforming the world...", Author = "John Doe",publishDate=new DateTime(2025,1,1), CategoryId = 1, FeatureImagePath= "tech-image-Jpg" },
               new Post { Id = 2, Title = "Healthy Living Tips", Content = "Maintaining a healthy lifestyle is crucial...", Author = "Jane Smith", publishDate = new DateTime(2025, 2, 1), CategoryId = 2, FeatureImagePath= "Healthy-image-Jp" },
               new Post { Id = 3, Title = "Top Travel Destinations for 2024", Content = "Discover the best travel spots for the upcoming year...", Author = "Emily Johnson", publishDate = new DateTime(2025, 1, 1), CategoryId = 3, FeatureImagePath= "lifeStyle-image-Jp" }
           );
             
        }
    }
}
    