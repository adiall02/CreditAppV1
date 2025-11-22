using Mortgage.Applicant.Core.Models;
using Mortgage.Applicant.Core.Models.Abstractions;

namespace Mortgage.Applicant.Services.Services;

public class SubmitService : ISubmitService
{
    private readonly IDraftService _draftService;
    private readonly IRateService _rateService;
    private readonly IQueuePublisher _queuePublisher;

    public SubmitService(IDraftService draftService, IRateService rateService, IQueuePublisher queuePublisher)
    {
        _draftService = draftService;
        _rateService = rateService;
        _queuePublisher = queuePublisher;
    }

    public async Task<ApplicationSubmission> SubmitAsync(string applicationId)
    {
        var draft = await _draftService.GetDraftAsync(applicationId);
        if (draft == null)
            throw new InvalidOperationException("Draft not found");

        var rate = await _rateService.GetMonthlyRateAsync(new RateQuoteRequest
        {
            RequestedAmount = draft.RequestedAmount,
            TermMonths = draft.TermMonths,
            AnnualIncome = draft.AnnualIncome,
            MonthlyDebt = draft.MonthlyDebt
        });

        var submission = new ApplicationSubmission
        {
            ApplicationId = draft.ApplicationId,
            ApplicantId = draft.ApplicantId,
            RequestedAmount = draft.RequestedAmount,
            TermMonths = draft.TermMonths,
            AnnualIncome = draft.AnnualIncome,
            MonthlyDebt = draft.MonthlyDebt,
            FinalMonthlyRate = rate
        };

        await _queuePublisher.PublishApplicationSubmittedAsync(submission);

        return submission;
    }
}