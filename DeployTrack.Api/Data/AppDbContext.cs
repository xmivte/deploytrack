using DeployTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeployTrack.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectEnvironment> Environments => Set<ProjectEnvironment>();
    public DbSet<Deployment> Deployments => Set<Deployment>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<RevokedAccessToken> RevokedAccessTokens => Set<RevokedAccessToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>(project =>
        {
            project.Property(p => p.Name).HasMaxLength(100).IsRequired();
            project.Property(p => p.Description).HasMaxLength(1000);
            project.Property(p => p.RepositoryUrl).HasMaxLength(300);
            project.Property(p => p.LogoUrl).HasMaxLength(300);
            project.HasIndex(p => p.Name).IsUnique();
        });

        modelBuilder.Entity<ProjectEnvironment>(environment =>
        {
            environment.Property(e => e.Name).HasMaxLength(50).IsRequired();
            environment.Property(e => e.Url).HasMaxLength(300);
            environment.Property(e => e.Region).HasMaxLength(50);
            environment.Property(e => e.Color).HasMaxLength(7);

            // Store the enum as text so the database shows "Production" instead of 3.
            environment.Property(e => e.Type).HasConversion<string>().HasMaxLength(20);

            // The same name may appear in different projects, but not twice in one project.
            environment.HasIndex(e => new { e.ProjectId, e.Name }).IsUnique();

            // Restrict means a project that still has environments cannot be deleted.
            // The API turns this rule into a 409 Conflict response.
            environment.HasOne(e => e.Project)
                .WithMany(p => p.Environments)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Deployment>(deployment =>
        {
            deployment.Property(d => d.Version).HasMaxLength(50).IsRequired();
            deployment.Property(d => d.CommitSha).HasMaxLength(40).IsRequired();
            deployment.Property(d => d.ReleaseNotes).HasMaxLength(2000);
            deployment.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);

            deployment.HasOne(d => d.Environment)
                .WithMany(e => e.Deployments)
                .HasForeignKey(d => d.EnvironmentId)
                .OnDelete(DeleteBehavior.Restrict);

            deployment.HasOne(d => d.CreatedByUser)
                .WithMany()
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Email).HasMaxLength(254).IsRequired();
            user.Property(u => u.PasswordHash).IsRequired();
            user.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            user.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<RefreshToken>(token =>
        {
            token.Property(t => t.TokenHash).HasMaxLength(64).IsRequired();
            token.HasIndex(t => t.TokenHash).IsUnique();

            // Deleting a user also deletes their refresh tokens.
            token.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RevokedAccessToken>(revoked =>
        {
            revoked.Property(r => r.Jti).HasMaxLength(64).IsRequired();
            revoked.HasIndex(r => r.Jti).IsUnique();
        });
    }
}
