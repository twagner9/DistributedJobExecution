using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Factories;
using DistributedJobExecution.Src.Models.Job;

namespace DistributedJobExecution.Tests;

public class PrintJobTests
{
    [Fact]
    public void Execute_ReturnsZero()
    {
        PrintJobFactory f = new();
        PrintJobContext ctx = new(1, "Test successful execution in PrintJob!");
        IJob job = f.CreateJob(ctx);
        Assert.Equal(0, job.Execute());
    }
}