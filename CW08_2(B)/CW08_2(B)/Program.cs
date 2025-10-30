using System;

public delegate void Notifier(string message);

class Program
{
    public static event Notifier OnMessage;
    static int counter = 0;
    static Notifier lambdaHandler;

    static void Main()
    {
        void NamedHandler(string msg) => Console.WriteLine($"Іменований метод: {msg}");
        lambdaHandler = (msg) => Console.WriteLine($"Лямбда: {msg}");
        OnMessage += NamedHandler;
        OnMessage += lambdaHandler;
        for (int i = 1; i <= 7; i++)
        {
            SafeInvoke($"Подія {i}");
        }
        Console.ReadKey();
    }
    static void SafeInvoke(string msg)
    {
        counter++;
        Console.WriteLine($"Виклик {counter}:");
        OnMessage?.Invoke(msg);
        if (counter == 5)
        {
            Console.WriteLine("Виконалось п'ять викликів, відписка від лямбди.");
            OnMessage -= lambdaHandler;
        }
    }
}
