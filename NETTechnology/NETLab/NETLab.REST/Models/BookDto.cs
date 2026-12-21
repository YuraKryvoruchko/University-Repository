namespace NETLab.REST.Models;

public class BookDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int YearPublished { get; set; }
    public int Pages { get; set; }
    public string Genre { get; set; } = string.Empty;
}
