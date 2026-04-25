using GSTRecon.Application.Interfaces;
using Hangfire;

namespace GSTRecon.Infrastructure.Jobs;

public sealed class HangfireBackgroundJobScheduler : IBackgroundJobScheduler
{
    private readonly IBackgroundJobClient _backgroundJobClient;

    public HangfireBackgroundJobScheduler(IBackgroundJobClient backgroundJobClient)
    {
        _backgroundJobClient = backgroundJobClient;
    }

    public void EnqueueReconciliationProcessing(Guid uploadBatchId)
    {
        _backgroundJobClient.Enqueue<IReconciliationProcessingJob>(
            job => job.ProcessUploadBatchAsync(uploadBatchId, CancellationToken.None));
    }
}
