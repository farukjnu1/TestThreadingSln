using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TestThreading
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a Timer object that knows to call our DisplayTimeEvent
            // method once every 100 milliseconds.
            Timer t = new Timer(DisplayTimeEvent, null, 0, 200);

            // Wait for the user to hit <Enter>
            Console.ReadLine();
        }

        private static void DisplayTimeEvent(Object o)
        {
            // Display the date/time when this method got called.
            Console.WriteLine("In TimerCallback: " + DateTime.Now);

            // Force a garbage collection to occur for this demo.
            GC.Collect();
        }

    }
}
