using DistributedJobExecution.Src.Models.Context;

namespace DistributedJobExecution.Src.Interfaces
{

    public interface IJob
    {
        JobContext Context { get; }
        // long jobId;
        public void Execute();
    }

    public interface IJob<T> : IJob
    {
        public T Result { get; }
    }
}