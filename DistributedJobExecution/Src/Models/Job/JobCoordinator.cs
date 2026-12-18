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

            // FIXME: questionable to have these subscribed to the same function; eventually there may be
            // some more effective logic for handling job failed.
            workers[i].JobCompleted += OnWorkerJobFinished;
            workers[i].JobFailed += OnWorkerJobFinished;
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

    public void OnWorkerJobFinished(object? sender, WorkerCompletedEventArgs args)
    {
        if (args.JobException != null)
        {
            Console.WriteLine($"\nJob Failed:\n{workers[args.ManagedThreadId].GetAssignedJobDetails()}\n");
            Console.WriteLine($"Exception message: {args.JobException.Message}\n");
        }
        workers[args.ManagedThreadId].ClearJob();
        availableWorkers.Enqueue(args.ManagedThreadId);
        TryAssignJob();
    }

    public void OnJobAddedToQueue(object? sender, EventArgs args)
    {
        TryAssignJob();
    }

    public void OnJobFailed(object? sender, WorkerCompletedEventArgs args)
    {

    }
}