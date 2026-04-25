namespace GSTRecon.Application.Interfaces;

public interface IReconciliationProcessingJob
{
    Task ProcessUploadBatchAsync(Guid uploadBatchId, CancellationToken cancellationToken);
}
