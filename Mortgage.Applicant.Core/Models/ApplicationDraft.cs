namespace Mortgage.Applicant.Core.Models;

public class ApplicationDraft
{
    public string ApplicationId { get; set; } = string.Empty;
    public string ApplicantId { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int TermMonths { get; set; }
    public decimal AnnualIncome { get; set; }
    public decimal MonthlyDebt { get; set; }
    public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;
}