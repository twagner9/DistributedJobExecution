using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;

namespace DistributedJobExecution.Src.Interfaces.Factory
{
    public interface JobFactory
    {
        IJob CreateJob(JobContext context);
    }
}