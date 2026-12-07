using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Interfaces.Factory;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Job;

namespace DistributedJobExecution.Src.Models.Factories
{
    public class MathJobFactory
    {
        public IJob CreateJob(MathJobContext context)
        {
            return new MathJob(context);
        }
    }
}