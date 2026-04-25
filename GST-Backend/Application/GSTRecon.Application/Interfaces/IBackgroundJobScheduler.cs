namespace GSTRecon.Application.Interfaces;

public interface IBackgroundJobScheduler
{
    void EnqueueReconciliationProcessing(Guid uploadBatchId);
}
