// Exceeding requirements:
//  - NegativeGoal: a "bad habit" goal type that subtracts points each time you slip.
//  - Leveling: every 1000 points is a level, with a title (up to "Mighty Ninja Unicorn")
//    and a progress bar shown with the score; a LEVEL UP message appears when you cross a threshold.
//  - Goals already completed (simple/checklist) award no further points if recorded again.
//  - Save/load is validated: a bad or missing file never wipes the current goals.
using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
