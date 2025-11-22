using Mortgage.Applicant.Core.Models;
using Mortgage.Applicant.Core.Models.Abstractions;

namespace Mortgage.Applicant.Services.Services;

public class DraftService : IDraftService
{
    private readonly Dictionary<string, ApplicationDraft> _store = new();

    public Task<ApplicationDraft?> GetDraftAsync(string applicationId)
    {
        _store.TryGetValue(applicationId, out var draft);
        return Task.FromResult(draft);
    }

    public Task SaveDraftAsync(ApplicationDraft draft)
    {
        draft.LastUpdatedUtc = DateTime.UtcNow;
        _store[draft.ApplicationId] = draft;
        return Task.CompletedTask;
    }

}