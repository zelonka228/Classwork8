using System;
using System;
using System.Collections.Generic;
using System.Linq;

public delegate void Notifier(string message);

class Program
{
    public static event Notifier OnMessage;

    static void Main()
    {
        void ShowMessage(string msg) => Console.WriteLine($"Іменований метод: {msg}");
        Notifier anon = delegate (string msg)
        {
            Console.WriteLine($"Анонімний метод: {msg}");
        };
        Notifier lambda = (msg) => Console.WriteLine($"Лямбда: {msg}");
        OnMessage += ShowMessage;
        OnMessage += anon;
        OnMessage += lambda;
        SafeInvoke("Нове повідомлення");
        Console.ReadKey();
    }
    static void SafeInvoke(string message)
    {
        OnMessage?.Invoke(message);
    }
}
