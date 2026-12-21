namespace NETLab.Infrastructure.Models;

public class MagazineModel : LibraryItemModel
{
    public string Publisher { get; set; } = string.Empty;
    public int IssueNumber { get; set; }
    public bool IsMonthly { get; set; }
}
