using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Execution;

namespace DistributedJobExecution.Src.Models.Job;

public class JobCoordinator
{
    private readonly JobQueue jobQueue;
    private readonly uint numAvailableWorkers = 4;
    private readonly Worker[] workers;
    private readonly Queue<int> availableWorkers = [];
    private readonly Lock jobRemovalLock = new();
    public JobCoordinator()
    {
        jobQueue = new();
        jobQueue.JobAdded += OnJobAddedToQueue;
        workers = new Worker[numAvailableWorkers];
        for (int i = 0; i < numAvailableWorkers; i++)
        {
            workers[i] = new Worker(i);
            workers[i].JobCompleted += OnWorkerJobFinished;
            availableWorkers.Enqueue(i);
        }
    }

    public void EnqueueJob(IJob job)
    {
        jobQueue.AddJob(job);
    }

    public void TryAssignJob()
    {
        lock (jobRemovalLock)
        {
            if (jobQueue.ReturnTotalNumJobs() > 0)
            {
                if (availableWorkers.Count > 0)
                {
                    int workerId = availableWorkers.Dequeue();
                    workers[workerId].ReceiveJob(jobQueue.RemoveJob());
                }
            }
        }
    }

    public void OnWorkerJobFinished(object? sender, WorkerCompletedEventArgs e)
    {
        workers[e.ManagedThreadId].ClearJob();
        availableWorkers.Enqueue(e.ManagedThreadId);
        TryAssignJob();
        Console.WriteLine($"Job returned a valid code: {e.ReturnCode}");
    }

    public void OnJobAddedToQueue(object? sender, EventArgs e)
    {
        TryAssignJob();
    }
}