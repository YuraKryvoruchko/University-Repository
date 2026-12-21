
namespace NETLab.Infrastructure.Models;

public class ReaderModel
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; }

    public ICollection<LoanModel> Loans { get; set; }
        = new List<LoanModel>();
}
