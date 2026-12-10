using System.Reflection.Metadata.Ecma335;
using DistributedJobExecution.Src.Interfaces;

namespace DistributedJobExecution.Src.Models.Execution;


public class WorkerCompletedEventArgs : EventArgs
{
    public int ManagedThreadId { get; }
    public int ReturnCode { get; set; }

    public WorkerCompletedEventArgs(int managedThreadId)
    {
        ManagedThreadId = managedThreadId;
    }
}
public class Worker
{
    private IJob receivedJob;
    public event EventHandler<WorkerCompletedEventArgs>? JobCompleted;
    public bool available = true;
    public readonly int id;


    public Worker(int id)
    {
        this.id = id;
    }
    public int StartWork()
    {
        available = false;
        int result = -1;
        Thread t = new(() =>
        {
            result = receivedJob.Execute();
        });
        t.Start();
        available = true;

        return result;
    }

    public void ReceiveJob(IJob newJob)
    {
        receivedJob = newJob;
        JobCompleted?.Invoke(this, new WorkerCompletedEventArgs(Environment.CurrentManagedThreadId));
    }
}
