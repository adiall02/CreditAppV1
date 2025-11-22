namespace Mortgage.Applicant.Core.Models.Abstractions;

public interface IRateService
{
    Task<decimal> GetMonthlyRateAsync(RateQuoteRequest request);
}