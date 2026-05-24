using btvn5.Models;
using Microsoft.EntityFrameworkCore;

namespace btvn5.Data;

public sealed class BookDbContext : DbContext
{
    public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("Category");
            e.HasKey(x => x.CategoryId);
            e.Property(x => x.CategoryName).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<Book>(e =>
        {
            e.ToTable("Book");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(150).IsRequired();
            e.Property(x => x.Author).HasMaxLength(150).IsRequired();
            e.Property(x => x.Price).HasColumnType("decimal(18,0)");
            e.Property(x => x.Description).HasColumnType("nvarchar(max)");
            e.Property(x => x.Image).HasMaxLength(100);
            e.HasOne<Category>()
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed demo data so UI has content immediately
        modelBuilder.Entity<Category>().HasData(BookDb.Categories);
        modelBuilder.Entity<Book>().HasData(BookDb.Books);
    }
}

