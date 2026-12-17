using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Job;
namespace DistributedJobExecution.Src.Models.Factories;

public class PrintJobFactory
{
    public IJob<bool> CreateJob(JobContext context)
    {
        return new PrintJob(context);
    }
}