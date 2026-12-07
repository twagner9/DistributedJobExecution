using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Factories;


namespace DistributedJobExecution.Tests;

public class MathJobTests
{
    private readonly MathJobFactory mathFactory = new();
    [Fact]
    public void Execute_Addition_ReturnsZeroOnSuccess()
    {
        // 1. Test typical case
        MathJobContext ctx = new(1, '+', 1.0, 1.0);
        IJob job = mathFactory.CreateJob(ctx);
        int res = job.Execute();
        Equals(res, 0);
    }

    [Fact]
    public void Execute_Division_ReturnsArgumentException()
    {
        MathJobContext ctx = new(1, '/', 2.0, 0);
        IJob job = mathFactory.CreateJob(ctx);
        Assert.Throws<ArgumentException>(() => job.Execute());
    }


}
