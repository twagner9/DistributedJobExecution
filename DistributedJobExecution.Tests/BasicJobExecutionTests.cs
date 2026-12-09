using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Factories;
using DistributedJobExecution.Src.Models.Job;
using DistributedJobExecution.Src.Utils;

namespace DistributedJobExecution.Tests;

public class BasicJobExecutionTests
{
    [Fact]
    public void Worker_Test_IJob_ExecuteReturnsSuccessCode()
    {
        MathJobFactory mathFactory = new();
        JobCoordinator jc = new();
        for (int i = 0; i < 10; i++)
        {
            JobContext ctx = new MathJobContext(Utils.AssignJobId(), '+', 1.0, 1.0);
            jc.EnqueueJob(mathFactory.CreateJob((MathJobContext)ctx));
        }

        jc.Begin();
    }

    [Fact]
    public void Worker_Test_MathJob_ExecuteReturnsArgumentException()
    {

    }
}