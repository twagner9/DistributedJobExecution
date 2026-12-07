using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
namespace DistributedJobExecution.Src.Models.Job;

public class PrintJob : IJob
{
    public JobContext Context { get; }
    private PrintJobContext PrintContext;

    public PrintJob(JobContext context)
    {
        PrintContext = (PrintJobContext)context;
        Context = context;
    }
    public int Execute()
    {
        Console.WriteLine(PrintContext.Msg);
        return 0;
    }
}