using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Interfaces.Factory;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Job;
namespace DistributedJobExecution.Src.Models.Factories;

public class PrintJobFactory : IJobFactory
{
    public IJob CreateJob(JobContext context)
    {
        return new PrintJob(context);
    }
}