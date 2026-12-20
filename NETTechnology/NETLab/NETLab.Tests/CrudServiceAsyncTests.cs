
using NETLab;
using NETLab.Common.Services;
using Xunit;

namespace Library.Tests;

public class CrudServiceAsyncTests
{
    private CrudServiceAsync<Book> CreateService()
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid() + ".json");

        return new CrudServiceAsync<Book>(path);
    }

    // CREATE TEST
    [Fact]
    public async Task CreateAsync_ShouldAddElement()
    {
        var service = CreateService();

        Book book = Book.CreateNew();

        bool result = await service.CreateAsync(book);

        Assert.True(result);

        Assert.Single(await service.ReadAllAsync());
    }

    // DUPLICATE TEST
    [Fact]
    public async Task CreateAsync_ShouldRejectDuplicate()
    {
        var service = CreateService();

        Book book = Book.CreateNew();

        await service.CreateAsync(book);

        bool result = await service.CreateAsync(book);

        Assert.False(result);
    }

    // READ TEST
    [Fact]
    public async Task ReadAsync_ShouldReturnElement()
    {
        var service = CreateService();

        Book book = Book.CreateNew();

        await service.CreateAsync(book);

        Book result = await service.ReadAsync(book.Id);

        Assert.Equal(book.Id, result.Id);
        Assert.Equal(book.Title, result.Title);
    }

    // READ ALL TEST
    [Fact]
    public async Task ReadAllAsync_ShouldReturnAllElements()
    {
        var service = CreateService();

        for (int i = 0; i < 5; i++)
        {
            await service.CreateAsync(Book.CreateNew());
        }

        var result = await service.ReadAllAsync();

        Assert.Equal(5, result.Count());
    }

    // PAGINATION TEST
    [Fact]
    public async Task ReadAllAsync_ShouldReturnCorrectPage()
    {
        var service = CreateService();

        for (int i = 0; i < 25; i++)
        {
            await service.CreateAsync(Book.CreateNew());
        }

        var result = await service.ReadAllAsync(2, 10);

        Assert.Equal(10, result.Count());
    }

    // UPDATE TEST
    [Fact]
    public async Task UpdateAsync_ShouldUpdateElement()
    {
        var service = CreateService();

        Book book = Book.CreateNew();

        await service.CreateAsync(book);

        book.Title = "Оновлена назва";

        bool result = await service.UpdateAsync(book);

        Book updated = await service.ReadAsync(book.Id);

        Assert.True(result);

        Assert.Equal("Оновлена назва", updated.Title);
    }

    // REMOVE TEST
    [Fact]
    public async Task RemoveAsync_ShouldRemoveElement()
    {
        var service = CreateService();

        Book book = Book.CreateNew();

        await service.CreateAsync(book);

        bool result = await service.RemoveAsync(book);

        Assert.True(result);

        Assert.Empty(await service.ReadAllAsync());
    }

    // SAVE TEST
    [Fact]
    public async Task SaveAsync_ShouldCreateFile()
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid() + ".json");

        var service = new CrudServiceAsync<Book>(path);

        await service.CreateAsync(Book.CreateNew());

        bool result = await service.SaveAsync();

        Assert.True(result);

        Assert.True(File.Exists(path));

        File.Delete(path);
    }

    // IENUMERABLE TEST
    [Fact]
    public async Task GetEnumerator_ShouldReturnAllElements()
    {
        var service = CreateService();

        for (int i = 0; i < 5; i++)
        {
            await service.CreateAsync(Book.CreateNew());
        }

        int count = service.Count();

        Assert.Equal(5, count);
    }
}
