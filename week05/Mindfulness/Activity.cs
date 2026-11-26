using System;
using System.Collections.Generic;
using System.Threading;

public abstract class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    protected Activity(string name, string description, int duration = 30)
    {
        _name = name;
        _description = description;
        _duration = duration;
    }

    protected int Duration
    {
        get { return _duration; }
        set { _duration = value > 0 ? value : 30; }
    }

    public string Name => _name;

    public abstract void Run();

    protected void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();
        Console.Write("How long, in seconds, would you like for your session? ");

        string input = Console.ReadLine();
        if (int.TryParse(input, out int seconds) && seconds > 0)
        {
            _duration = seconds;
        }
        else
        {
            _duration = 30;
            Console.WriteLine("Invalid input; defaulting session duration to 30 seconds.");
            ShowSpinner(2);
        }

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(4);
    }

    protected void ShowSpinner(int seconds)
    {
        List<string> frames = new List<string> { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int index = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(frames[index % frames.Count]);
            Thread.Sleep(200);
            Console.Write("\b \b");
            index++;
        }
    }

    protected void ShowCountDown(int seconds)
    {
        for (int i = seconds; i >= 1; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);

            string digits = i.ToString();
            Console.Write(new string('\b', digits.Length) + new string(' ', digits.Length) + new string('\b', digits.Length));
        }
    }

    protected string GetNonRepeatingItem(List<string> sourceList, List<string> usedList, Random rng)
    {
        if (usedList.Count >= sourceList.Count)
        {
            usedList.Clear();
        }

        List<string> remaining = new List<string>();
        foreach (string item in sourceList)
        {
            if (!usedList.Contains(item))
            {
                remaining.Add(item);
            }
        }

        string chosen = remaining[rng.Next(remaining.Count)];
        usedList.Add(chosen);
        return chosen;
    }
}
