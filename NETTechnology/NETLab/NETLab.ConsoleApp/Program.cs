
using Microsoft.EntityFrameworkCore;
using NETLab.Common.Models;
using NETLab.Common.Services;
using NETLab.Infrastructure;
using NETLab.Infrastructure.Models;
using NETLab.Infrastructure.Repositories;

namespace NETLab.ConsoleApp;

internal class Program
{
    static async Task Main(string[] args)
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite("Data Source=library.db")
            .Options;

        await using var context = new LibraryContext(options);

        // Створення бази даних
        await context.Database.MigrateAsync();

        Console.WriteLine("==================================");
        Console.WriteLine("       LIBRARY DATABASE");
        Console.WriteLine("==================================");
        Console.WriteLine($"Database: {Path.GetFullPath("library.db")}");
        Console.WriteLine();

        // Репозиторії
        var bookRepository = new Repository<BookModel>(context);
        var magazineRepository = new Repository<MagazineModel>(context);
        var readerRepository = new Repository<ReaderModel>(context);

        // CRUD-сервіси
        var bookService = new CrudServiceAsync<Book, BookModel>(
            bookRepository,
            ModelMapper.ToModel,
            ModelMapper.ToEntity);

        var magazineService = new CrudServiceAsync<Magazine, MagazineModel>(
            magazineRepository,
            ModelMapper.ToModel,
            ModelMapper.ToEntity);

        var readerService = new CrudServiceAsync<Reader, ReaderModel>(
            readerRepository,
            ModelMapper.ToModel,
            ModelMapper.ToEntity);

        // ==================================
        // ДОДАВАННЯ КНИГ
        // ==================================

        Console.WriteLine("\n========== ADDING BOOKS ==========");

        int booksCount = await context.Books.CountAsync();

        for (int i = booksCount; i < 10; i++)
        {
            var book = Book.CreateNew();

            bool result = await bookService.CreateAsync(book);

            Console.WriteLine($"Book {i + 1}: {(result ? "Added" : "Failed")}");
        }

        // ==================================
        // ДОДАВАННЯ ЖУРНАЛІВ
        // ==================================

        Console.WriteLine("\n========== ADDING MAGAZINES ==========");

        int magazinesCount = await context.Magazines.CountAsync();

        for (int i = magazinesCount; i < 10; i++)
        {
            var magazine = Magazine.CreateNew();

            bool result = await magazineService.CreateAsync(magazine);

            Console.WriteLine($"Magazine {i + 1}: {(result ? "Added" : "Failed")}");
        }

        // ==================================
        // ДОДАВАННЯ ЧИТАЧІВ
        // ==================================

        Console.WriteLine("\n========== ADDING READERS ==========");

        int readersCount = await context.Readers.CountAsync();

        for (int i = readersCount; i < 10; i++)
        {
            var reader = Reader.CreateNew();

            bool result = await readerService.CreateAsync(reader);

            Console.WriteLine($"Reader {i + 1}: {(result ? "Added" : "Failed")}");
        }

        // ==================================
        // ДОДАВАННЯ ВИДАЧ КНИГ (LOANS)
        // ==================================

        Console.WriteLine("\n========== ADDING LOANS ==========");

        var existingLoans = await context.Loans.CountAsync();

        if (existingLoans < 10)
        {
            var loanBooks = await context.Books.ToListAsync();
            var loanReaders = await context.Readers.ToListAsync();

            if (loanBooks.Count == 0 || loanReaders.Count == 0)
            {
                Console.WriteLine("Cannot create loans: books or readers are missing.");
            }
            else
            {
                for (int i = existingLoans; i < 10; i++)
                {
                    var loan = new LoanModel
                    {
                        Id = Guid.NewGuid(),
                        ReaderId = loanReaders[i % loanReaders.Count].Id,
                        BookId = loanBooks[i % loanBooks.Count].Id,
                        LoanDate = DateTime.UtcNow.AddDays(-i),
                        ReturnDate = i % 3 == 0
                            ? DateTime.UtcNow.AddDays(-i + 2)
                            : null
                    };

                    await context.Loans.AddAsync(loan);

                    Console.WriteLine(
                        $"Loan {i + 1}: Reader {loan.ReaderId}, Book {loan.BookId}");
                }

                await context.SaveChangesAsync();
            }
        }

        // ==================================
        // ЗБЕРЕЖЕННЯ
        // ==================================

        await bookService.SaveAsync();
        await magazineService.SaveAsync();
        await readerService.SaveAsync();

        // ==================================
        // ВИВЕДЕННЯ КНИГ
        // ==================================

        Console.WriteLine("\n========== BOOKS ==========");

        var books = (await bookService.ReadAllAsync()).ToList();

        foreach (var book in books)
        {
            Console.WriteLine($"ID: {book.Id}");
            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine("---------------------------");
        }

        // ==================================
        // ВИВЕДЕННЯ ЖУРНАЛІВ
        // ==================================

        Console.WriteLine("\n======== MAGAZINES ========");

        var magazines = (await magazineService.ReadAllAsync()).ToList();

        foreach (var magazine in magazines)
        {
            Console.WriteLine($"ID: {magazine.Id}");
            Console.WriteLine($"Title: {magazine.Title}");
            Console.WriteLine("---------------------------");
        }

        // ==================================
        // ВИВЕДЕННЯ ЧИТАЧІВ
        // ==================================

        Console.WriteLine("\n========= READERS =========");

        var readers = (await readerService.ReadAllAsync()).ToList();

        foreach (var reader in readers)
        {
            Console.WriteLine($"ID: {reader.Id}");
            Console.WriteLine($"Name: {reader.FullName}");
            Console.WriteLine($"Email: {reader.Email}");
            Console.WriteLine($"Registered: {reader.RegisteredAt}");
            Console.WriteLine("---------------------------");
        }

        // ==================================
        // PAGINATION
        // ==================================

        Console.WriteLine("\n====== PAGINATION ======");

        var firstPage = await bookService.ReadAllAsync(1, 3);

        foreach (var book in firstPage)
        {
            Console.WriteLine($"Book: {book.Title}");
        }

        // ==================================
        // READ BY ID
        // ==================================

        Console.WriteLine("\n======== READ BY ID ========");

        if (books.Any())
        {
            var foundBook = await bookService.ReadAsync(books.First().Id);

            if (foundBook != null)
            {
                Console.WriteLine($"Found: {foundBook.Title}");
            }
        }

        // ==================================
        // UPDATE
        // ==================================

        Console.WriteLine("\n========= UPDATE =========");

        if (books.Any())
        {
            var bookToUpdate = books.First();

            bookToUpdate.Title = "Оновлена назва книги";

            bool updated = await bookService.UpdateAsync(bookToUpdate);

            Console.WriteLine(updated
                ? "Book updated successfully."
                : "Book update failed.");
        }

        // ==================================
        // ФІНАЛЬНА ПЕРЕВІРКА БАЗИ
        // ==================================

        Console.WriteLine("\n======= DATABASE SUMMARY =======");

        Console.WriteLine($"Books: {await context.Books.CountAsync()}");
        Console.WriteLine($"Magazines: {await context.Magazines.CountAsync()}");
        Console.WriteLine($"Readers: {await context.Readers.CountAsync()}");

        Console.WriteLine("\nDatabase operations completed!");
        Console.WriteLine($"Database location: {Path.GetFullPath("library.db")}");
    }
}
