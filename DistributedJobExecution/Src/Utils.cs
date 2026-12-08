namespace DistributedJobExecution.Src.Utils;

public class Utils
{
    public static ulong NextJobId { get; set; } = 1;
    private readonly static Lock IncrementLock = new();
    public static ulong AssignJobId()
    {
        lock (IncrementLock)
        {
            NextJobId++;
            return NextJobId;
        }
    }
}