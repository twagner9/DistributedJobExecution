using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;
using DistributedJobExecution.Src.Models.Execution;
using DistributedJobExecution.Src.Models.Factories;
using DistributedJobExecution.Src.Models.Job;
using DistributedJobExecution.Src.Utils;

namespace DistributedJobExecution.Tests;

public class WorkerTests
{
    [Fact]
    public void Test_Worker_RunningJob()
    {
        // TODO: want to assert something out of this test
        Worker testWorker = new(1);
        MathJobContext ctx = new(Utils.AssignJobId(), '*', 4.0, 4.0);
        MathJobFactory mathFactory = new();

        testWorker.ReceiveJob(mathFactory.CreateJob(ctx));
    }

    [Fact]
    public void Test_Worker_HandlesJobException()
    {
        throw new NotImplementedException();

        JobCoordinator jc = new();
        Worker testWorker = new(1);
        MathJobContext ctx = new(Utils.AssignJobId(), '/', 4.0, 0.0);
        MathJobFactory mathFactory = new();

        Assert.Throws<DivideByZeroException>(() => testWorker.ReceiveJob(mathFactory.CreateJob(ctx)));
    }

    [Fact]
    public void Test_Worker_ProcessFails()
    {

    }

    [Fact]
    public void Test_Worker_StartJobWithNullJobObject()
    {
        Worker w = new(1);
        Assert.Throws<InvalidOperationException>(() => w.StartWork());
    }

    [Fact]
    public void Test_Worker_ExceptionOnNullJobReceived()
    {
        Worker w = new(1);
        IJob? nullJob = null;
        Assert.Throws<ArgumentNullException>(() => w.ReceiveJob(nullJob));
    }
}