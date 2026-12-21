using Microsoft.EntityFrameworkCore;
using NETLab.Common.Interfaces;
using NETLab.Common.Models;
using NETLab.Common.Services;
using NETLab.Infrastructure;
using NETLab.Infrastructure.Models;
using NETLab.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var databasePath = Path.GetFullPath(
    Path.Combine(
        builder.Environment.ContentRootPath,
        "..",
        "NETLab.ConsoleApp",
        "library.db"));

builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));

// Repository
builder.Services.AddScoped<Repository<BookModel>>();
builder.Services.AddScoped<Repository<ReaderModel>>();

// Book service
builder.Services.AddScoped<ICrudServiceAsync<Book>>(provider =>
    new CrudServiceAsync<Book, BookModel>(
        provider.GetRequiredService<Repository<BookModel>>(),
        ModelMapper.ToModel,
        ModelMapper.ToEntity));

// Reader service
builder.Services.AddScoped<ICrudServiceAsync<Reader>>(provider =>
    new CrudServiceAsync<Reader, ReaderModel>(
        provider.GetRequiredService<Repository<ReaderModel>>(),
        ModelMapper.ToModel,
        ModelMapper.ToEntity));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();