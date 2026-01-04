using System;
using System.Threading;
using System.Threading.Tasks;

namespace LockObject
{
    public class Program
    {
        static SemaphoreSlim myLock = new SemaphoreSlim(1);

        static async Task AccessSharedData(string name)
        {
            Console.WriteLine($"{name} is waiting to access shared data.");

            await myLock.WaitAsync();

            try
            {
                Console.WriteLine($"{name} has entered and is working with shared data.");
                await Task.Delay(5000); // Simulate work
                Console.WriteLine($"{name} is done and his leaving the shared data.");
            }
            finally
            {
                myLock.Release();
            }
        }

        static async Task Main(string[] args)
        {
            Task t1 = AccessSharedData("User 1");
            Task t2 = AccessSharedData("User 2");
            Task t3 = AccessSharedData("User 3");
          
            await Task.WhenAll(t1, t2, t3);
        }
    }
}
