using System.Text;
using System.Text.Json;
using Azure.Storage.Queues;
using Microsoft.Extensions.Options;
using Mortgage.Applicant.Core.Models;
using Mortgage.Applicant.Core.Models.Abstractions;

namespace Mortgage.Applicant.Infrastructure.Messaging;

public class QueuePublisher : IQueuePublisher
{
    private readonly QueueClient _applicationSubmittedQueue;

    public QueuePublisher(IOptions<QueueOptions> options)
    {
        var o = options.Value;
        _applicationSubmittedQueue = new QueueClient(o.ConnectionString, o.ApplicationSubmittedQueue);
        _applicationSubmittedQueue.CreateIfNotExists();
    }

    public async Task PublishApplicationSubmittedAsync(ApplicationSubmission submission)
    {
        var json = JsonSerializer.Serialize(submission);
        var bytes = Encoding.UTF8.GetBytes(json);
        var base64 = Convert.ToBase64String(bytes);
        await _applicationSubmittedQueue.SendMessageAsync(base64);
    }
}