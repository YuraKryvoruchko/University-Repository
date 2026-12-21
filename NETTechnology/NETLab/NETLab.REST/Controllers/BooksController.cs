using Microsoft.AspNetCore.Mvc;
using NETLab.Common.Interfaces;
using NETLab.Common.Models;
using NETLab.REST.Models;

namespace NETLab.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly ICrudServiceAsync<Book> _bookService;

    public BooksController(ICrudServiceAsync<Book> bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
    {
        var books = await _bookService.ReadAllAsync();

        return Ok(books.Select(book => new BookDto
        {
            Id = book.GetId(),
            Title = book.Title,
            Author = book.Author,
            YearPublished = book.YearPublished,
            Pages = book.Pages,
            Genre = book.Genre
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookDto>> GetById(Guid id)
    {
        try
        {
            var book = await _bookService.ReadAsync(id);

            return Ok(new BookDto
            {
                Id = book.GetId(),
                Title = book.Title,
                Author = book.Author,
                YearPublished = book.YearPublished,
                Pages = book.Pages,
                Genre = book.Genre
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(CreateBookDto dto)
    {
        var book = new Book(
            Guid.NewGuid(),
            dto.Title,
            dto.YearPublished,
            dto.Author,
            dto.Pages,
            dto.Genre);

        var result = await _bookService.CreateAsync(book);

        if (!result)
            return Conflict("Не вдалося створити книгу.");

        var response = new BookDto
        {
            Id = book.GetId(),
            Title = book.Title,
            Author = book.Author,
            YearPublished = book.YearPublished,
            Pages = book.Pages,
            Genre = book.Genre
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateBookDto dto)
    {
        try
        {
            // Перевіряємо, чи існує книга.
            await _bookService.ReadAsync(id);

            var updatedBook = new Book(
                id,
                dto.Title,
                dto.YearPublished,
                dto.Author,
                dto.Pages,
                dto.Genre);

            var result = await _bookService.UpdateAsync(updatedBook);

            if (!result)
                return BadRequest("Не вдалося оновити книгу.");

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var book = await _bookService.ReadAsync(id);
            var result = await _bookService.RemoveAsync(book);

            if (!result)
                return BadRequest("Не вдалося видалити книгу.");

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
