// Events — Very Deep
// Explains publisher-subscriber pattern, event handler signature, EventArgs, and memory leak caution.
using System;

namespace CSharpVeryDeep.Advanced
{
    public class EventsDeep
    {
        public void Run()
        {
            Console.WriteLine("-- Events Demo --");

            var publisher = new TimerPublisher();
            var subscriber = new TimerSubscriber();

            publisher.Tick += subscriber.OnTick;
            publisher.Start(3); // tick 3 times

            // Unsubscribe to avoid memory leaks in long-running apps
            publisher.Tick -= subscriber.OnTick;
        }
    }

    public class TickEventArgs : EventArgs
    {
        public int TickCount { get; set; }
    }

    public class TimerPublisher
    {
        public event EventHandler<TickEventArgs> Tick;

        public void Start(int times)
        {
            for (int i = 1; i <= times; i++)
            {
                System.Threading.Thread.Sleep(200); // simulate work
                OnTick(new TickEventArgs { TickCount = i });
            }
        }

        protected virtual void OnTick(TickEventArgs e)
        {
            Tick?.Invoke(this, e);
        }
    }

    public class TimerSubscriber
    {
        public void OnTick(object sender, TickEventArgs e)
        {
            Console.WriteLine($"Tick received: {e.TickCount}");
        }
    }
}
