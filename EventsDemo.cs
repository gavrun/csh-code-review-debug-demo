using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csh_code_review_debug_demo
{
    /// <summary>
    /// EventsDemo – Demonstrates event handling, custom EventArgs, multicast invocation lists, and common event-related bugs.
    ///
    /// Topics: defining and subscribing to events, raising events, custom EventArgs, handler invocation order, exception safety, memory leaks, unsubscribing.
    ///
    /// Bug markers:
    /// - BUG: Intentional event‑related error or bug
    /// - TODO: Steps to fix the bug
    /// - HINT: Debugging guidance
    /// - FIX: Expected solution approach
    ///
    /// DEBUGGING TIPS:
    /// - Set breakpoints inside event‑raising methods and subscriber handlers to inspect call stacks and invocation order.
    /// - Use the Immediate Window to inspect delegate invocation lists (e.g. publisher.MyEvent?.GetInvocationList()).
    /// - Observe behavior when subscriber goes out of scope or fails to unsubscribe (possible memory leak).
    /// - When exceptions occur in event handlers, use first‑chance exceptions and step through the remaining handlers.
    /// </summary>

    internal class EventsDemo
    {
        public static void Run()
        {
            SubscriptionOrderBug();
            NullRefEventBug();
            HandlerExceptionBug();
            MemoryLeakEventBug();
        }

        private static void SubscriptionOrderBug()
        {
            var publisher = new Publisher("OrderPublisher");

            // BUG: Triggering event before any subscriber is attached → no handler is called
            publisher.RaiseMessage("Message before subscribe");

            // TODO: Attach subscriber before raising event
            // HINT: Set breakpoint on publisher.RaiseMessage
            // FIX: Move subscription before invoking the event
            var subscriber = new Subscriber("One");
            subscriber.Subscribe(publisher);

            publisher.RaiseMessage("Message after subscribe");
        }

        private static void NullRefEventBug()
        {
            var publisher = new Publisher("NullCheckPublisher");

            // BUG: publisher.MyEvent is never checked for null → NullReferenceException
            // TODO: Add null‑conditional operator before invocation
            // HINT: Observe exception thrown inside RaiseUnsafe
            publisher.RaiseUnsafe("Hello?");
        }

        private static void HandlerExceptionBug()
        {
            var publisher = new Publisher("ExceptionPublisher");
            var good = new Subscriber("GoodHandler");
            var bad = new Subscriber("BadHandler");

            good.Subscribe(publisher);
            bad.SubscribeThrowing(publisher);
            publisher.RaiseMessage("First");

            // BUG: BadHandler throws in its handler and prevents GoodHandler from executing in subsequent calls (multicast chain stops)
            // TODO: Catch exceptions during invocation to allow remaining handlers to run
            // HINT: Step through invocation list inside RaiseMessage
            // FIX: Wrap each handler invocation in try/catch
            publisher.RaiseMessage("Second");
        }

        private static void MemoryLeakEventBug()
        {
            var publisher = new Publisher("LeakPublisher");

            // subscriber local variable goes out of scope but never unsubscribes → event keeps reference → memory leak
            CreateAndForgetSubscriber(publisher);

            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("Forcing GC. Number of subscribers (should be 0): " +
                publisher.GetSubscriberCount());
            // TODO: Provide mechanism to unsubscribe
            // HINT: Use WeakReference or proper dispose/unsubscribe pattern
            // FIX: Implement IDisposable on subscriber and call Unsubscribe or publisher.MyEvent -= handler
        }

        private static void CreateAndForgetSubscriber(Publisher pub)
        {
            var subscriber = new Subscriber("Transient");
            subscriber.Subscribe(pub);
            // subscriber goes out of scope here; never unsubscribed
        }

        private class Publisher
        {
            public event EventHandler<MessageEventArgs>? MessageEvent;

            public string Name { get; }

            public Publisher(string name)
            {
                Name = name;
            }

            public void RaiseMessage(string text)
            {
                Console.WriteLine($"[{Name}] Raising message: {text}");
                // Correct invocation: null‑safe, iterate through invocation list catching exceptions
                foreach (EventHandler<MessageEventArgs>? handler in MessageEvent?.GetInvocationList() ?? Array.Empty<Delegate>())
                {
                    try
                    {
                        handler?.Invoke(this, new MessageEventArgs(text));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[{Name}] Handler threw: {ex.GetType().Name} – continuing.");
                    }
                }
            }

            public void RaiseUnsafe(string text)
            {
                Console.WriteLine($"[{Name}] Raising unsafe: {text}");
                // BUG: no null check → throws if MessageEvent is null
                MessageEvent!(this, new MessageEventArgs(text)); // BUG
            }

            public int GetSubscriberCount()
            {
                return MessageEvent?.GetInvocationList().Length ?? 0;
            }
        }

        private class Subscriber
        {
            public string Id { get; }
            public Subscriber(string id) => Id = id;

            public void Subscribe(Publisher pub)
                => pub.MessageEvent += HandleMessage;

            public void SubscribeThrowing(Publisher pub)
                => pub.MessageEvent += HandleAndThrow;

            public void Unsubscribe(Publisher pub)
                => pub.MessageEvent -= HandleMessage;

            private void HandleMessage(object sender, MessageEventArgs e)
            {
                Console.WriteLine($"[{Id}] Received message: {e.Text}");
            }

            private void HandleAndThrow(object sender, MessageEventArgs e)
            {
                Console.WriteLine($"[{Id}] About to throw!");
                throw new InvalidOperationException("Intentional failure");
            }
        }

        private class MessageEventArgs : EventArgs
        {
            public string Text { get; }
            public MessageEventArgs(string text) => Text = text;
        }
    }
}
