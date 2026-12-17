using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Job;

namespace DistributedJobExecution.Src.Models.Factories
{
    public class MathJobFactory
    {
        public IJob<double> CreateJob(MathJobContext context)
        {
            return new MathJob(context);
        }
    }
}