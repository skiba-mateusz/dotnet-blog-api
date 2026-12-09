using Blog.Model.Forum;
using Blog.Model.Identity;
using Microsoft.EntityFrameworkCore;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.DataAccess;

public class BlogDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Thread> Threads { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }

    public BlogDbContext(DbContextOptions<BlogDbContext> opts): base(opts)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        CreatingThreads(modelBuilder);
        CreatingUsers(modelBuilder);
        CreatingPosts(modelBuilder);
        CreatingComments(modelBuilder);
        CreatingRoles(modelBuilder);
        CreatingUserRoles(modelBuilder);
    }

    private void CreatingUsers(ModelBuilder modelBuilder)
    {
        var userBuilder = modelBuilder.Entity<User>();

        userBuilder.HasKey(u => u.Id);

        userBuilder.Property(u => u.Username).HasMaxLength(50).IsRequired();
        userBuilder.Property(u => u.Email).HasMaxLength(100).IsRequired();
        userBuilder.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
        userBuilder.Property(u => u.CreatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        userBuilder.Property(u => u.DeletedAt).HasPrecision(3);

        userBuilder.HasIndex(u => u.Email).IsUnique().HasFilter("[DeletedAt] IS NULL");

        userBuilder.HasQueryFilter("UserSoftDelete", u => u.DeletedAt == null);
    }

    private void CreatingThreads(ModelBuilder modelBuilder)
    {
        var threadBuilder = modelBuilder.Entity<Thread>();

        threadBuilder.HasKey(t => t.Id);

        threadBuilder.Property(t => t.Title).HasMaxLength(200).IsRequired();
        threadBuilder.Property(t => t.CreatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        threadBuilder.Property(t => t.DeletedAt).HasPrecision(3);

        threadBuilder.HasOne(t => t.User)
            .WithMany(u => u.Threads)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        threadBuilder.HasIndex(t => t.UserId);

        threadBuilder.HasQueryFilter(t => t.DeletedAt == null);
    }

    private void CreatingPosts(ModelBuilder modelBuilder)
    {
        var postsBuilder = modelBuilder.Entity<Post>();

        postsBuilder.HasKey(p => p.Id);

        postsBuilder.Property(p => p.Content).IsRequired();
        postsBuilder.Property(p => p.CreatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        postsBuilder.Property(p => p.DeletedAt).HasPrecision(3);

        postsBuilder.HasOne(p => p.Thread)
            .WithMany(t => t.Posts)
            .HasForeignKey(p => p.ThreadId)
            .OnDelete(DeleteBehavior.Restrict);

        postsBuilder.HasOne(p => p.User)
            .WithMany(u => u.Posts)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        postsBuilder.HasIndex(p => p.ThreadId);
        postsBuilder.HasIndex(p => p.UserId);

        postsBuilder.HasQueryFilter(p => p.DeletedAt == null && p.Thread!.DeletedAt == null);
    }

    private void CreatingComments(ModelBuilder modelBuilder)
    {
        var commentBuilder = modelBuilder.Entity<Comment>();

        commentBuilder.HasKey(c => c.Id);

        commentBuilder.Property(c => c.Content).HasMaxLength(300).IsRequired();
        commentBuilder.Property(c => c.CreatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        commentBuilder.Property(c => c.DeletedAt).HasPrecision(3);

        commentBuilder.HasOne(c => c.Post)
            .WithMany(p => p.Comments)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Restrict);

        commentBuilder.HasOne(c => c.User)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        commentBuilder.HasIndex(c => c.PostId);
        commentBuilder.HasIndex(c => c.UserId);

        commentBuilder.HasQueryFilter(c => c.DeletedAt == null && c.Post!.DeletedAt == null && c.Post!.Thread!.DeletedAt == null);
    }

    private void CreatingRoles(ModelBuilder modelBuilder)
    {
        var rolesBuilder = modelBuilder.Entity<Role>();

        rolesBuilder.HasKey(r => r.Id);

        rolesBuilder.Property(r => r.Name).HasMaxLength(50).IsRequired();
        rolesBuilder.Property(r => r.Description).HasMaxLength(300);

        rolesBuilder.HasIndex(r => r.Name).IsUnique();
    }


    private void CreatingUserRoles(ModelBuilder modelBuilder)
    {
        var userRolesBuilder = modelBuilder.Entity<UserRole>();

        userRolesBuilder.HasKey(ur => new { ur.UserId, ur.RoleId });

        userRolesBuilder.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId);
        userRolesBuilder.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId);

        userRolesBuilder.HasQueryFilter(ur => ur.User!.DeletedAt == null);
    }
}
