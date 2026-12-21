namespace NETLab.Infrastructure.Models;

public class LoanModel
{
    public Guid Id { get; set; }

    public Guid ReaderId { get; set; }
    public Guid BookId { get; set; }

    public DateTime LoanDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public ReaderModel Reader { get; set; } = null!;
    public BookModel Book { get; set; } = null!;
}