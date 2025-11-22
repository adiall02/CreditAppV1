namespace Mortgage.Applicant.Core.Models.Abstractions;

public interface IQueuePublisher
{
    Task PublishApplicationSubmittedAsync(ApplicationSubmission submission);
}