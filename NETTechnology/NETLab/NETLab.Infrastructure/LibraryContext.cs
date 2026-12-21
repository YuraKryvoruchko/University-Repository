using Microsoft.EntityFrameworkCore;
using NETLab.Infrastructure.Models;

namespace NETLab.Infrastructure;

public class LibraryContext : DbContext
{
    public DbSet<LibraryItemModel> LibraryItems => Set<LibraryItemModel>();
    public DbSet<BookModel> Books => Set<BookModel>();
    public DbSet<MagazineModel> Magazines => Set<MagazineModel>();
    public DbSet<ReaderModel> Readers => Set<ReaderModel>();
    public DbSet<LoanModel> Loans => Set<LoanModel>();

    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TPT inheritance
        modelBuilder.Entity<LibraryItemModel>()
            .ToTable("LibraryItems");

        modelBuilder.Entity<BookModel>()
            .ToTable("Books");

        modelBuilder.Entity<MagazineModel>()
            .ToTable("Magazines");

        modelBuilder.Entity<LibraryItemModel>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<LibraryItemModel>()
            .Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<BookModel>()
            .Property(x => x.Author)
            .IsRequired()
            .HasMaxLength(150);

        modelBuilder.Entity<MagazineModel>()
            .Property(x => x.Publisher)
            .IsRequired()
            .HasMaxLength(150);

        // Reader
        modelBuilder.Entity<ReaderModel>()
            .ToTable("Readers");

        modelBuilder.Entity<ReaderModel>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<ReaderModel>()
            .HasIndex(x => x.Email)
            .IsUnique();

        // Reader 1 : N Loans
        modelBuilder.Entity<LoanModel>()
            .HasOne(x => x.Reader)
            .WithMany(x => x.Loans)
            .HasForeignKey(x => x.ReaderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Book 1 : 1 Loan
        modelBuilder.Entity<LoanModel>()
            .HasOne(x => x.Book)
            .WithOne(x => x.Loan)
            .HasForeignKey<LoanModel>(x => x.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LoanModel>()
            .HasIndex(x => x.BookId)
            .IsUnique();

        modelBuilder.Entity<LoanModel>()
            .ToTable("Loans");
    }
}
