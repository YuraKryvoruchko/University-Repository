using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NETLab.Common.Models;
using NETLab.Common.Services;
using NETLab.Infrastructure;
using NETLab.Infrastructure.Models;
using NETLab.Infrastructure.Repositories;
using Xunit;

namespace NETLab.Tests;

public class CrudServiceAsyncTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly LibraryContext _context;

    private readonly CrudServiceAsync<Book, BookModel> _service;

    public CrudServiceAsyncTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new LibraryContext(options);

        _context.Database.EnsureCreated();

        var repository = new Repository<BookModel>(_context);

        _service = new CrudServiceAsync<Book, BookModel>(
            repository,
            ModelMapper.ToModel,
            ModelMapper.ToEntity);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task CreateAsync_ShouldAddElement()
    {
        var book = Book.CreateNew();

        bool result = await _service.CreateAsync(book);

        Assert.True(result);

        var books = await _service.ReadAllAsync();

        Assert.Single(books);
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectDuplicate()
    {
        var book = Book.CreateNew();

        await _service.CreateAsync(book);

        bool result = await _service.CreateAsync(book);

        Assert.False(result);
    }

    [Fact]
    public async Task ReadAsync_ShouldReturnElement()
    {
        var book = Book.CreateNew();

        await _service.CreateAsync(book);

        var result = await _service.ReadAsync(book.Id);

        Assert.Equal(book.Id, result.Id);
        Assert.Equal(book.Title, result.Title);
    }

    [Fact]
    public async Task ReadAllAsync_ShouldReturnAllElements()
    {
        for (int i = 0; i < 5; i++)
        {
            await _service.CreateAsync(Book.CreateNew());
        }

        var result = await _service.ReadAllAsync();

        Assert.Equal(5, result.Count());
    }

    [Fact]
    public async Task ReadAllAsync_ShouldReturnCorrectPage()
    {
        for (int i = 0; i < 25; i++)
        {
            await _service.CreateAsync(Book.CreateNew());
        }

        var result = await _service.ReadAllAsync(2, 10);

        Assert.Equal(10, result.Count());
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateElement()
    {
        var book = Book.CreateNew();

        await _service.CreateAsync(book);

        book.Title = "Оновлена назва";

        bool result = await _service.UpdateAsync(book);

        var updated = await _service.ReadAsync(book.Id);

        Assert.True(result);
        Assert.Equal("Оновлена назва", updated.Title);
    }

    [Fact]
    public async Task RemoveAsync_ShouldRemoveElement()
    {
        var book = Book.CreateNew();

        await _service.CreateAsync(book);

        bool result = await _service.RemoveAsync(book);

        Assert.True(result);

        var books = await _service.ReadAllAsync();

        Assert.Empty(books);
    }

    [Fact]
    public async Task SaveAsync_ShouldReturnTrue()
    {
        await _service.CreateAsync(Book.CreateNew());

        bool result = await _service.SaveAsync();

        Assert.True(result);
    }
}
