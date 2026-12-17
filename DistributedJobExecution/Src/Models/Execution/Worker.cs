using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using DistributedJobExecution.Src.Interfaces;

namespace DistributedJobExecution.Src.Models.Execution;


public class WorkerCompletedEventArgs : EventArgs
{
    public int ManagedThreadId { get; }
    public Exception? JobException { get; set; }

    public WorkerCompletedEventArgs(int managedThreadId, Exception e)
    {
        ManagedThreadId = managedThreadId;
        JobException = e;
    }
}
public class Worker
{
    private IJob? receivedJob = null;
    public event EventHandler<WorkerCompletedEventArgs>? JobCompleted;
    public event EventHandler<WorkerCompletedEventArgs>? JobFailed;
    public readonly int id;
    private int jobReturnCode = -1;

    public Worker(int id)
    {
        this.id = (id < 0) ? throw new ArgumentException("Invalid thread ID passed.") : id;
    }
    public void StartWork()
    {
        // Handle exceptions async where possible
        if (receivedJob == null) throw new InvalidOperationException("Trying to begin thread execution with null job; check Job is being properly assigned.");
        Thread t = new(() =>
        {
            try
            {
                receivedJob.Execute();
                JobCompleted?.Invoke(this, new WorkerCompletedEventArgs(id, null));
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception thrown: {e.Message}");
                JobFailed?.Invoke(this, new WorkerCompletedEventArgs(id, e));
            }
        });
        t.Start();
    }

    public void ReceiveJob(IJob? newJob)
    {
        // Check if job is null during assignment; if it is, throw the InvalidOperationException.
        receivedJob = newJob ?? throw new ArgumentNullException(nameof(newJob));
        StartWork();
    }

    public void ClearJob()
    {
        receivedJob = null;
    }

    public string GetAssignedJobDetails()
    {
        return receivedJob?.Context.GetJobDetails() ?? throw new NullReferenceException();
    }

    public void SendJobFailed()
    {

    }
}
