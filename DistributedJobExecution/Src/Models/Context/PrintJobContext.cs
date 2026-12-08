using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using Microsoft.VisualBasic;

namespace DistributedJobExecution.Src.Models.Job;

public class PrintJobContext : JobContext
{
    // long JobId { get; }
    public string Msg { get; }

    public PrintJobContext(ulong id, string msg)
    {
        JobId = id;
        Msg = msg;
    }
}