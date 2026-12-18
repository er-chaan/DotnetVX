using DotnetVX.Api.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotnetVX.Api.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<AuthAccount> AuthAccounts => Set<AuthAccount>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(u => u.LastName).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(200).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Role).HasMaxLength(40).IsRequired();
            entity.Property(u => u.Department).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<AuthAccount>(entity =>
        {
            entity.ToTable("auth_accounts");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Email).HasMaxLength(200).IsRequired();
            entity.HasIndex(a => a.Email).IsUnique();
            entity.Property(a => a.Name).HasMaxLength(150).IsRequired();
            entity.Property(a => a.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(a => a.Role).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Token).HasMaxLength(256).IsRequired();
            entity.HasIndex(t => t.Token).IsUnique();
            entity.HasOne(t => t.AuthAccount)
                .WithMany(a => a.RefreshTokens)
                .HasForeignKey(t => t.AuthAccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
