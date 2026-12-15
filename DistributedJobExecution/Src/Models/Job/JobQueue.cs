using DistributedJobExecution.Src.Interfaces;

namespace DistributedJobExecution.Src.Models.Job;

public class JobQueue
{
    public event EventHandler? JobAdded;
    private readonly Queue<IJob> jobs = [];
    public void AddJob(IJob jobToAdd)
    {
        jobs.Enqueue(jobToAdd);
        JobAdded?.Invoke(this, EventArgs.Empty);
    }

    public IJob RemoveJob()
    {
        return jobs.Dequeue();
    }

    public int ReturnTotalNumJobs()
    {
        return jobs.Count;
    }
}