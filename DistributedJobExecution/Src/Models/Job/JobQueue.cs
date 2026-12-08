using DistributedJobExecution.Src.Interfaces;

namespace DistributedJobExecution.Src.Models.Job;

public class JobQueue
{
    private readonly Queue<IJob> jobs = [];
    public void AddJob(IJob jobToAdd)
    {
        jobs.Enqueue(jobToAdd);
    }

    public IJob RemoveJob()
    {
        return jobs.Dequeue();
    }
}