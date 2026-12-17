using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Factories;
using DistributedJobExecution.Src.Utils;


namespace DistributedJobExecution.Tests;

public class MathJobTests
{
    private readonly MathJobFactory mathFactory = new();
    [Fact]
    public void Test_Execute_AdditionJobSucceeds()
    {
        // 1. Test typical case
        MathJobContext ctx = new(Utils.AssignJobId(), '+', 1.0, 1.0);
        IJob<double> job = mathFactory.CreateJob(ctx);
        job.Execute();
        Assert.Equal(2.0, job.Result);
    }

    [Fact]
    public void Test_Execute_MultiplicationJobSucceeds()
    {
        // 1. Test typical case
        MathJobContext ctx = new(Utils.AssignJobId(), '*', 10.0, 10.0);
        IJob<double> job = mathFactory.CreateJob(ctx);
        job.Execute();
        Assert.Equal(100.0, job.Result);
    }

    [Fact]
    public void Test_Execute_SubtractionJobSucceeds()
    {
        // 1. Test typical case
        MathJobContext ctx = new(Utils.AssignJobId(), '-', -10.0, -5.0);
        IJob<double> job = mathFactory.CreateJob(ctx);
        job.Execute();
        Assert.Equal(-5.0, job.Result);
    }

    [Fact]
    public void Test_Execute_DivisionJobSucceeds()
    {
        // 1. Test typical case
        MathJobContext ctx = new(Utils.AssignJobId(), '/', 16.0, 4.0);
        IJob<double> job = mathFactory.CreateJob(ctx);
        job.Execute();
        Assert.Equal(4.0, job.Result);
    }

    [Fact]
    public void Execute_Division_ReturnsArgumentException()
    {
        MathJobContext ctx = new(Utils.AssignJobId(), '/', 2.0, 0);
        IJob job = mathFactory.CreateJob(ctx);
        Assert.Throws<DivideByZeroException>(() => job.Execute());
    }

    [Fact]
    public void Execute_InvalidOperationReturnsArgException()
    {
        MathJobContext ctx = new(Utils.AssignJobId(), '8', 2.0, 0);
        IJob job = mathFactory.CreateJob(ctx);
        Assert.Throws<ArgumentException>(() => job.Execute());
    }


}
