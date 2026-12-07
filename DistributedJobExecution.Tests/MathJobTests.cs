using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Factories;


namespace DistributedJobExecution.Tests;

public class MathJobTests
{
    [Fact]
    public void Execute_Addition_ReturnsExpectedResult()
    {
        MathJobFactory mathFactory = new();
        MathJobContext ctx = new(1, '+', 1.0, 1.0);
        IJob job = mathFactory.CreateJob(ctx);
        int res = job.Execute();
        Equals(res, 0);
    }
}
