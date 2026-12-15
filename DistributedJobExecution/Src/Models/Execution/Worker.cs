using System.Data;
using System.Reflection.Metadata.Ecma335;
using DistributedJobExecution.Src.Interfaces;

namespace DistributedJobExecution.Src.Models.Execution;


public class WorkerCompletedEventArgs : EventArgs
{
    public int ManagedThreadId { get; }
    public int ReturnCode { get; set; }

    public WorkerCompletedEventArgs(int managedThreadId, int jobReturnCode)
    {
        ManagedThreadId = managedThreadId;
        ReturnCode = jobReturnCode;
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
        this.id = id;
    }
    public void StartWork()
    {
        if (receivedJob == null) throw new InvalidOperationException("Trying to begin thread execution with null job; check Job is being properly assigned.");
        Thread t = new(() =>
        {
            try
            {
                jobReturnCode = receivedJob.Execute();
                JobCompleted?.Invoke(this, new WorkerCompletedEventArgs(id, jobReturnCode));

            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception thrown: {e.Message}");
                // FIXME: -1 is a placeholder
                JobFailed?.Invoke(this, new WorkerCompletedEventArgs(id, -1));

            }
        });
        t.Start();
    }

    public void ReceiveJob(IJob newJob)
    {
        // Check if job is null during assignment; if it is, throw the InvalidOperationException.
        receivedJob = newJob ?? throw new ArgumentNullException(nameof(newJob));
        StartWork();
    }

    public void ClearJob()
    {
        receivedJob = null;
    }

    public void SendJobFailed()
    {

    }
}
