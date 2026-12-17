namespace DistributedJobExecution.Src.Models.Context
{
    public abstract class JobContext
    {
        protected ulong JobId { get; set; }
        public abstract string GetJobDetails();
    }
}