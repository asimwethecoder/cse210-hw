using System;
using System.Collections.Generic;

/*
 * Exceeding Requirements Notes:
 * 1. Non-repeating selection: prompts and reflection questions are tracked so every
 *    item is shown once before any repeats (see Activity.GetNonRepeatingItem).
 * 2. Session activity counter: counts activities completed during this run and
 *    shows a per-activity summary when the user quits.
 * 3. Activity is an abstract base class with an abstract Run(), so all activities
 *    are used polymorphically; the activity objects live for the whole session so
 *    the non-repeating tracking persists across repeated runs.
 */

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, Activity> activities = new Dictionary<string, Activity>
        {
            { "1", new BreathingActivity() },
            { "2", new ReflectionActivity() },
            { "3", new ListingActivity() }
        };
        Dictionary<string, int> completed = new Dictionary<string, int>();
        int total = 0;
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim();

            if (choice == "4" || choice == null)
            {
                running = false;
            }
            else if (activities.TryGetValue(choice, out Activity activity))
            {
                activity.Run();
                total++;
                completed[activity.Name] = completed.GetValueOrDefault(activity.Name) + 1;
            }
            else
            {
                Console.WriteLine("Please enter a number from 1 to 4.");
                System.Threading.Thread.Sleep(1200);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Session complete! Activities finished this session: {total}");
        foreach (var entry in completed)
        {
            Console.WriteLine($"  {entry.Key}: {entry.Value}");
        }
    }
}
