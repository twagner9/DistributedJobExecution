using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Execution;

namespace DistributedJobExecution.Src.Models.Job;

public class JobCoordinator
{
    private readonly JobQueue jobQueue;
    private readonly uint numAvailableWorkers = 4;
    private readonly Worker[] workers;
    public JobCoordinator()
    {
        jobQueue = new();
        workers = new Worker[numAvailableWorkers];
        for (int i = 0; i < workers.Length; i++)
        {
            workers[i] = new Worker();
            workers[i].JobCompleted += OnWorkerJobFinished;
        }
    }

    public void AssignJob()
    {
        // TODO: poll workers for an available
        IJob job = jobQueue.RemoveJob();
        bool assigned = false;
        while (!assigned)
        {
            foreach (Worker w in workers)
            {
                if (w.available)
                {
                    w.ReceiveJob(job);
                    assigned = true;
                }
            }

            Task.Delay(1000);
        }
    }

    public void EnqueueJob(IJob job)
    {
        jobQueue.AddJob(job);
    }

    public void Begin()
    {

    }

    public void OnWorkerJobFinished(object? sender, EventArgs e)
    {

    }
}