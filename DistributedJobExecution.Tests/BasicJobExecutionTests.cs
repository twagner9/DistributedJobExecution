using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Factories;
using DistributedJobExecution.Src.Models.Job;
using DistributedJobExecution.Src.Utils;

namespace DistributedJobExecution.Tests;

public class BasicJobExecutionTests
{
    [Fact]
    public void JobCoordinator_Test_IJob_ExecuteReturnsSuccessCode()
    {
        // TODO: what do I want to test here?
        MathJobFactory mathFactory = new();
        JobCoordinator jc = new();
        for (int i = 0; i < 10; i++)
        {
            JobContext ctx = new MathJobContext(Utils.AssignJobId(), '+', 1.0, 1.0);
            jc.EnqueueJob(mathFactory.CreateJob((MathJobContext)ctx));
        }
    }

    [Fact]
    public void JobCoordinator_Test_JobFinsihedSequence()
    {
        JobCoordinator jc = new();
        // Now, want to check whether the events are being received properly within the Coordinator's Workers
        // Whether Worker is again made available
        // Whether a new job is checked for
        // Handle jobs with exceptions without disrupting other jobs
    }
}