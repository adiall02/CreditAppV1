namespace Mortgage.Applicant.Core.Models.Abstractions;

public interface IDraftService
{
    Task<ApplicationDraft?> GetDraftAsync(string applicationId);
    Task SaveDraftAsync(ApplicationDraft draft);
}