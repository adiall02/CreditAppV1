namespace Mortgage.Applicant.Core.Models.Abstractions;

public interface IUserDataService
{
    Task<ApplicantProfile?> GetProfileAsync(string applicantId);

}