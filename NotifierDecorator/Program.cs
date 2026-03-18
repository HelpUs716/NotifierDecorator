using System;

namespace NotifierDecorator
{
    interface INotifier
    {
        void Send(string message);
    }

    class BaseNotifier : INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"Базовое уведомление: {message}");
        }
    }

    abstract class NotifierDecorator : INotifier
    {
        protected INotifier _notifier;

        public NotifierDecorator(INotifier notifier)
        {
            _notifier = notifier;
        }

        public virtual void Send(string message)
        {
            _notifier.Send(message);
        }
    }

    class SMSNotifier : NotifierDecorator
    {
        public SMSNotifier(INotifier notifier) : base(notifier) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"SMS отправлено: {message}");
        }
    }

    class SlackNotifier : NotifierDecorator
    {
        public SlackNotifier(INotifier notifier) : base(notifier) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"Slack отправлено: {message}");
        }
    }

    class FacebookNotifier : NotifierDecorator
    {
        public FacebookNotifier(INotifier notifier) : base(notifier) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"Facebook отправлено: {message}");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("СИСТЕМА ОПОВЕЩЕНИЙ (ДЕКОРАТОР)\n");


            Console.WriteLine("1. Базовое уведомление:");
            INotifier notifier1 = new BaseNotifier();
            notifier1.Send("Привет!");

            Console.WriteLine();


            Console.WriteLine("2. Базовое + SMS:");
            INotifier notifier2 = new SMSNotifier(new BaseNotifier());
            notifier2.Send("Привет!");

            Console.WriteLine();


            Console.WriteLine("3. Базовое + SMS + Slack:");
            INotifier notifier3 = new SlackNotifier(new SMSNotifier(new BaseNotifier()));
            notifier3.Send("Привет!");

            Console.WriteLine();


            Console.WriteLine("4. SMS + Slack + Facebook (без базового):");
            INotifier notifier4 = new FacebookNotifier(
                                    new SlackNotifier(
                                        new SMSNotifier(
                                            new BaseNotifier())));
            notifier4.Send("Важное сообщение!");

            Console.WriteLine();

            Console.WriteLine("5. Slack + Facebook:");
            INotifier notifier5 = new FacebookNotifier(
                                    new SlackNotifier(
                                        new BaseNotifier()));
            notifier5.Send("Hello!");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}