using Microsoft.Extensions.Caching.Memory;
using Mortgage.Applicant.Core.Models;
using Mortgage.Applicant.Core.Models.Abstractions;

namespace Mortgage.Applicant.Services.Services;

public class RateService : IRateService
{
    private readonly IMemoryCache _cache;

    public RateService(IMemoryCache cache)
    {
        _cache = cache;
        SeedRates();
    }

    private void SeedRates()
    {
        _cache.Set("rate:360:lowLtv", 0.045m);
        _cache.Set("rate:360:highLtv", 0.055m);
        _cache.Set("rate:180:lowLtv", 0.04m);
        _cache.Set("rate:180:highLtv", 0.05m);
    }

    public Task<decimal> GetMonthlyRateAsync(RateQuoteRequest request)
    {
        var ratio = request.RequestedAmount / Math.Max(request.AnnualIncome, 1);
        var ltvBucket = ratio < 3m ? "lowLtv" : "highLtv";
        var key = $"rate:{request.TermMonths}:{ltvBucket}";
        var rate = _cache.Get<decimal?>(key) ?? 0.06m;
        return Task.FromResult(rate);
    }
}