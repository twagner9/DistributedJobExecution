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
        IJob<bool> job = f.CreateJob(ctx);
        job.Execute();
        Assert.True(job.Result);
    }

    [Fact]
    public void Execute_ThrowsArgumentExceptionWithEmptyOrNullMessage()
    {
        PrintJobFactory f = new();
        PrintJobContext ctx = new(1, "");
        IJob<bool> job = f.CreateJob(ctx);
        Assert.Throws<ArgumentException>(() => job.Execute());

        ctx = new(2, null!);
        job = f.CreateJob(ctx);
        Assert.Throws<ArgumentException>(() => job.Execute());
    }
}