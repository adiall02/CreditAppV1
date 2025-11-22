using Mortgage.Applicant.Core.Models;
using Mortgage.Applicant.Core.Models.Abstractions;

namespace Mortgage.Applicant.Infrastructure.Messaging;

public class UserDataService : IUserDataService
{
    public Task<ApplicantProfile?> GetProfileAsync(string applicantId)
    {
        var profile = new ApplicantProfile
        {
            ApplicantId = applicantId,
            FullName = "Test User",
            AnnualIncome = 95000,
            ExistingDebt = 15000
        };

        return Task.FromResult<ApplicantProfile?>(profile);
    }
}