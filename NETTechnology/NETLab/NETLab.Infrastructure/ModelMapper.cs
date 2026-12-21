using NETLab.Common.Models;
using NETLab.Infrastructure.Models;

namespace NETLab.Infrastructure;

public static class ModelMapper
{
    public static BookModel ToModel(Book book)
    {
        return new BookModel
        {
            Id = book.GetId(),
            Title = book.Title,
            Author = book.Author,
            YearPublished = book.YearPublished,
            Pages = book.Pages,
            Genre = book.Genre
        };
    }

    public static Book ToEntity(BookModel model)
    {
        return new Book(model.Id, model.Title, model.YearPublished,
            model.Author, model.Pages, model.Genre);
    }

    public static MagazineModel ToModel(Magazine magazine)
    {
        return new MagazineModel
        {
            Id = magazine.GetId(),
            Title = magazine.Title,
            YearPublished = magazine.YearPublished,
            Publisher = magazine.Publisher,
            IssueNumber = magazine.IssueNumber,
            IsMonthly = magazine.IsMonthly
        };
    }

    public static Magazine ToEntity(MagazineModel model)
    {
        return new Magazine(model.Id, model.Title, model.YearPublished,
            model.IssueNumber, model.Publisher, model.IsMonthly);
    }

    public static ReaderModel ToModel(Reader reader)
    {
        return new ReaderModel
        {
            Id = reader.Id,
            FullName = reader.FullName,
            Email = reader.Email,
            RegisteredAt = reader.RegisteredAt
        };
    }


    public static Reader ToEntity(ReaderModel model)
    {
        return new Reader(model.Id, model.FullName, model.Email)
        {
            RegisteredAt = model.RegisteredAt
        };
    }
}
