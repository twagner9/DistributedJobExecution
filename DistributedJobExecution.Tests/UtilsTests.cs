using DistributedJobExecution.Src.Utils;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.Interfaces;

namespace DistributedJobExecution.Tests;

public class TestUtils
{
    [Fact]
    public void Utils_AssignJobId_ThreadSafelyAssignsAndUpdates()
    {
        // NOTE: ALWAYS MAKE SURE THAT NUM_GENERATIONS / NUM_THREADS GIVES WHOLE NUMBER
        const int NUM_THREADS = 4;
        const int NUM_GENERATIONS = 10000;
        List<Thread> threads = [];
        Lock additionLock = new();
        HashSet<ulong> generatedIds = [];

        for (int i = 0; i < NUM_THREADS; i++)
        {
            threads.Add(new Thread(() =>
            {
                for (int i = 0; i < NUM_GENERATIONS / NUM_THREADS; i++)
                {
                    ulong id = Utils.AssignJobId();

                    lock (additionLock)
                    {
                        generatedIds.Add(id);
                    }
                }
            }));
        }

        foreach (Thread t in threads) t.Start();

        foreach (Thread t in threads) t.Join();


        Assert.Equal(10000, generatedIds.Count);
    }
}
