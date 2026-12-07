using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Factories;
using DistributedJobExecution.Src.Models.Job;

namespace DistributedJobExecution.Tests;

public class MathJobFactoryTests
{
    [Fact]
    public void CreateJob_ReturnsCorrectType()
    {
        MathJobFactory f = new();
        IJob job = f.CreateJob(new MathJobContext(1, '+', 2.0, 2.0));
        Assert.IsType<MathJob>(job, exactMatch: true);
    }
}