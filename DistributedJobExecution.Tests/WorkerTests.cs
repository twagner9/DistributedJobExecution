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
    public async Task Test_Worker_SendsJobException()
    {
        Worker testWorker = new(1);
        MathJobContext ctx = new(Utils.AssignJobId(), '/', 4.0, 0.0);
        MathJobFactory mathFactory = new();

        // Subscribe to the event so that I can inspect the arguments.
        TaskCompletionSource<WorkerCompletedEventArgs> tcs = new();
        testWorker.JobFailed += (sender, args) =>
        {
            tcs.TrySetResult(args);
        };

        // Async operation needs to run in full before checking eventArgs
        testWorker.ReceiveJob(mathFactory.CreateJob(ctx));

        WorkerCompletedEventArgs args = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.IsType<DivideByZeroException>(args.JobException);
        Assert.Equal(1, args.ManagedThreadId);
    }

    [Fact]
    public async Task Test_Worker_CompletesJobSuccessfully()
    {
        Worker testWorker = new(1);
        MathJobContext ctx = new(Utils.AssignJobId(), '/', 16.0, 4.0);
        MathJobFactory mathFactory = new();
        TaskCompletionSource<WorkerCompletedEventArgs> tcs = new();
        testWorker.JobCompleted += (sender, args) =>
        {
            tcs.TrySetResult(args);
        };

        testWorker.ReceiveJob(mathFactory.CreateJob(ctx));
        WorkerCompletedEventArgs args = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Null(args.JobException);
        Assert.Equal(1, args.ManagedThreadId);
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