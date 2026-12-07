using DistributedJobExecution.Src.Models.Context;

namespace DistributedJobExecution.Src.Interfaces
{

    public interface IJob
    {
        JobContext Context { get; }
        // long jobId;
        public int Execute();
    }
}