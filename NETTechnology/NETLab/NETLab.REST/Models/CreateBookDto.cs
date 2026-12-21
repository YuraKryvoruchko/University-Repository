namespace NETLab.REST.Models;

public class CreateBookDto
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int YearPublished { get; set; }
    public int Pages { get; set; }
    public string Genre { get; set; } = string.Empty;
}
