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
    private IJob receivedJob;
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
        Thread t = new(() =>
        {
            try
            {
                jobReturnCode = receivedJob.Execute();
                JobCompleted?.Invoke(this, new WorkerCompletedEventArgs(Environment.CurrentManagedThreadId, jobReturnCode));
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception thrown: {e.Message}");
                // FIXME: -1 is a placeholder
                JobFailed.Invoke(this, new WorkerCompletedEventArgs(Environment.CurrentManagedThreadId, -1));

            }
        });
        t.Start();
    }

    public void ReceiveJob(IJob newJob)
    {
        receivedJob = newJob;
    }

    public void SendJobFailed()
    {

    }
}
