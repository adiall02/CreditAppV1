namespace Mortgage.Applicant.Infrastructure.Messaging;

public class QueueOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string ApplicationSubmittedQueue { get; set; } = "q-application-submitted";
}