namespace Mortgage.Applicant.Core.Models;

public class ApplicantProfile
{
    public string ApplicantId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public decimal AnnualIncome { get; set; }
    public decimal ExistingDebt { get; set; }
}