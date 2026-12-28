using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using Renoir.Persistence.Models;

namespace Renoir.Persistence.Data;

public sealed class RenoirDbContext : DbContext
{
    public RenoirDbContext(
        DbContextOptions<RenoirDbContext> options)
        : base(options)
    {
        
    }

    public DbSet<DocumentRow> Documents =>
        Set<DocumentRow>();

    public DbSet<DocumentItemRow> DocumentItems =>
        Set<DocumentItemRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

         modelBuilder.Entity<DocumentRow>(entity =>
        {
            entity.ToTable("Documents");

            entity.HasKey(document => document.Id);

            entity.Property(document => document.Id)
                .ValueGeneratedNever();

            entity.Property(document => document.Title)
                .IsRequired();

            entity.HasIndex(document => document.ProductId);

            entity.HasMany(document => document.Items)
                .WithOne()
                .HasForeignKey(item => item.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DocumentItemRow>(entity =>
        {
            entity.ToTable("DocumentItems");

            entity.HasKey(item => new
            {
                item.DocumentId,
                item.Id
            });

            entity.Property(item => item.Id)
                .ValueGeneratedNever();

            entity.Property(item => item.Description)
                .IsRequired();
        });
    }
}