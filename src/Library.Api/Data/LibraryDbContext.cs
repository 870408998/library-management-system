using Library.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Data;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ReaderProfile> ReaderProfiles => Set<ReaderProfile>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.UserName).IsUnique();
            entity.Property(x => x.UserName).HasMaxLength(64);
            entity.Property(x => x.DisplayName).HasMaxLength(64);
            entity.Property(x => x.Role).HasMaxLength(32);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(64);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasIndex(x => x.Isbn).IsUnique();
            entity.Property(x => x.Title).HasMaxLength(160);
            entity.Property(x => x.Isbn).HasMaxLength(32);
            entity.Property(x => x.Author).HasMaxLength(96);
            entity.Property(x => x.Status).HasMaxLength(24);
            entity.HasOne(x => x.Category).WithMany(x => x.Books).HasForeignKey(x => x.CategoryId);
        });

        modelBuilder.Entity<BookCopy>(entity =>
        {
            entity.HasIndex(x => x.InventoryCode).IsUnique();
            entity.Property(x => x.InventoryCode).HasMaxLength(48);
            entity.Property(x => x.Status).HasMaxLength(24);
            entity.HasOne(x => x.Book).WithMany(x => x.Copies).HasForeignKey(x => x.BookId);
        });

        modelBuilder.Entity<ReaderProfile>(entity =>
        {
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(64);
            entity.Property(x => x.Email).HasMaxLength(128);
            entity.Property(x => x.Phone).HasMaxLength(32);
            entity.Property(x => x.Status).HasMaxLength(24);
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.Property(x => x.Status).HasMaxLength(24);
            entity.HasOne(x => x.Reader).WithMany(x => x.Loans).HasForeignKey(x => x.ReaderId);
            entity.HasOne(x => x.Book).WithMany(x => x.Loans).HasForeignKey(x => x.BookId);
            entity.HasOne(x => x.BookCopy).WithMany(x => x.Loans).HasForeignKey(x => x.BookCopyId);
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.Property(x => x.Status).HasMaxLength(24);
            entity.HasOne(x => x.Reader).WithMany(x => x.Reservations).HasForeignKey(x => x.ReaderId);
            entity.HasOne(x => x.Book).WithMany(x => x.Reservations).HasForeignKey(x => x.BookId);
        });
    }
}
