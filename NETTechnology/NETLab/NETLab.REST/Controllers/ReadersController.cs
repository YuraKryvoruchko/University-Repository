using Microsoft.AspNetCore.Mvc;
using NETLab.Common.Interfaces;
using NETLab.Common.Models;
using NETLab.REST.Models;

namespace NETLab.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReadersController : ControllerBase
{
    private readonly ICrudServiceAsync<Reader> _readerService;

    public ReadersController(ICrudServiceAsync<Reader> readerService)
    {
        _readerService = readerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReaderDto>>> GetAll()
    {
        var readers = await _readerService.ReadAllAsync();

        return Ok(readers.Select(reader => new ReaderDto
        {
            Id = reader.Id,
            FullName = reader.FullName,
            Email = reader.Email,
            RegisteredAt = reader.RegisteredAt
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReaderDto>> GetById(Guid id)
    {
        try
        {
            var reader = await _readerService.ReadAsync(id);

            return Ok(new ReaderDto
            {
                Id = reader.Id,
                FullName = reader.FullName,
                Email = reader.Email,
                RegisteredAt = reader.RegisteredAt
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<ReaderDto>> Create(CreateReaderDto dto)
    {
        var reader = new Reader(
            Guid.NewGuid(),
            dto.FullName,
            dto.Email);

        var result = await _readerService.CreateAsync(reader);

        if (!result)
            return Conflict("Не вдалося створити читача.");

        var response = new ReaderDto
        {
            Id = reader.Id,
            FullName = reader.FullName,
            Email = reader.Email,
            RegisteredAt = reader.RegisteredAt
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateReaderDto dto)
    {
        try
        {
            var existingReader = await _readerService.ReadAsync(id);

            var updatedReader = new Reader(
                id,
                dto.FullName,
                dto.Email)
            {
                RegisteredAt = existingReader.RegisteredAt
            };

            var result = await _readerService.UpdateAsync(updatedReader);

            if (!result)
                return BadRequest("Не вдалося оновити читача.");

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
            var reader = await _readerService.ReadAsync(id);
            var result = await _readerService.RemoveAsync(reader);

            if (!result)
                return BadRequest("Не вдалося видалити читача.");

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}