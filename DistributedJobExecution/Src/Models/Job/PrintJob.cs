using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
namespace DistributedJobExecution.Src.Models.Job;

public class PrintJob : IJob<bool>
{
    public JobContext Context { get; private set; }
    public bool Result { get; private set; }
    private readonly PrintJobContext PrintContext;

    public PrintJob(JobContext context)
    {
        PrintContext = (PrintJobContext)context;
        Context = context;
    }
    public void Execute()
    {
        if (PrintContext.Msg == "" || PrintContext.Msg == null)
        {
            Result = false;
            throw new ArgumentException("PrintJob message must contain content.");
        }
        Console.WriteLine(PrintContext.Msg);
        Result = true;
    }
}