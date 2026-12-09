using System.Reflection.Metadata.Ecma335;
using DistributedJobExecution.Src.Interfaces;

namespace DistributedJobExecution.Src.Models.Execution;

public class Worker
{
    private IJob receivedJob;
    public event EventHandler? JobCompleted;
    public bool available = true;


    public Worker()
    {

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
        JobCompleted?.Invoke(this, EventArgs.Empty);
    }
}