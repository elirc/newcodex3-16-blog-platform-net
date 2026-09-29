using BlogPlatform.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Api.Infrastructure;

public sealed class BlogDbContext(DbContextOptions<BlogDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<WorkflowHistory> WorkflowHistory => Set<WorkflowHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Roles).HasConversion<string>();
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasIndex(post => post.Slug).IsUnique();
            entity.HasIndex(post => new { post.AuthorId, post.Status });
            entity.HasIndex(post => new { post.Status, post.PublishedAt });
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasIndex(comment => new { comment.PostId, comment.Status });
            entity.HasIndex(comment => new { comment.Status, comment.CreatedAt });
        });

        modelBuilder.Entity<WorkflowHistory>()
            .HasIndex(item => new { item.PostId, item.CreatedAt });
    }
}
