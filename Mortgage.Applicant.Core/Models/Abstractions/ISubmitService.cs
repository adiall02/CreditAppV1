namespace Mortgage.Applicant.Core.Models.Abstractions;

public interface ISubmitService
{
    Task<ApplicationSubmission> SubmitAsync(string applicationId);
}