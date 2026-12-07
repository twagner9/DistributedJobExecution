using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;

namespace DistributedJobExecution.Src.Interfaces.Factory
{
    public interface IJobFactory
    {
        IJob CreateJob(JobContext context);
    }
}