namespace Mortgage.Applicant.Core.Models;

public class RateQuoteRequest
{
    public decimal RequestedAmount { get; set; }
    public int TermMonths { get; set; }
    public decimal AnnualIncome { get; set; }
    public decimal MonthlyDebt { get; set; }
}