using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Factories;
using DistributedJobExecution.Src.Models.Job;

namespace DistributedJobExecution.Tests;

public class PrintJobFactoryTests
{
    [Fact]
    public void CreateJob_ReturnsCorrectType()
    {
        PrintJobFactory f = new();
        PrintJobContext ctx = new(1, "Test PrintJobFactory returns correct type.");
        IJob job = f.CreateJob(ctx);
        Assert.IsType<PrintJob>(job);
    }
}