using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Factories;

namespace DistributedJobExecution.Tests;

public class BasicJobTests
{
    [Fact]
    public void TestJobFactory()
    {
        MathJobFactory mathFactory = new();
        MathJobContext mathContext = new(1, '+', 1.0, 1.0);
        IJob curJob = mathFactory.CreateJob(mathContext);
        int res = curJob.Execute();
        Equals(res, 0);
    }
}