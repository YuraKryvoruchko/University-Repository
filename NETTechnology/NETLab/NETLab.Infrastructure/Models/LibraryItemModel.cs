namespace NETLab.Infrastructure.Models;

public abstract class LibraryItemModel
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public int YearPublished { get; set; }
}
