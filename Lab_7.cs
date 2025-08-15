using System;
using System.Collections.Generic;
using System.Linq;

public class UserFitness
{
    public string Name { get; set; }
    public int[] DailySteps { get; set; }
    public int[] DailyCalories { get; set; }
    public int StepGoal { get; set; }
    public int CalorieGoal { get; set; }

    public UserFitness(string name, int[] dailySteps, int[] dailyCalories, int stepGoal, int calorieGoal)
    {
        Name = name;

        if (dailySteps.Length != 7 || dailyCalories.Length != 7)
        {
            throw new ArgumentException("Daily steps and calories arrays must have a length of 7.");
        }

        DailySteps = dailySteps;
        DailyCalories = dailyCalories;
        StepGoal = stepGoal;
        CalorieGoal = calorieGoal;
    }

    public double AverageSteps()
    {
        return DailySteps.Average();
    }

    public double AverageCalories()
    {
        return DailyCalories.Average();
    }

    public string BestDay()
    {
        int bestDayIndex = 0;
        for (int i = 1; i < DailySteps.Length; i++)
        {
            if (DailySteps[i] > DailySteps[bestDayIndex])
            {
                bestDayIndex = i;
            }
        }
        return DayOfWeek(bestDayIndex);
    }

    private string DayOfWeek(int dayIndex)
    {
        switch (dayIndex)
        {
            case 0: return "Sunday";
            case 1: return "Monday";
            case 2: return "Tuesday";
            case 3: return "Wednesday";
            case 4: return "Thursday";
            case 5: return "Friday";
            case 6: return "Saturday";
            default: return "Unknown";
        }
    }

    public bool OnTrack()
    {
        int daysMetGoals = 0;
        for (int i = 0; i < DailySteps.Length; i++)
        {
            if (DailySteps[i] >= StepGoal && DailyCalories[i] <= CalorieGoal)
            {
                daysMetGoals++;
            }
        }
        return daysMetGoals >= 5;
    }
}

public class FitnessTracker
{
    public static void Main(string[] args)
    {
        List<UserFitness> users = new List<UserFitness>();

        // Input user data
        while (true)
        {
            Console.Write("Enter user name (or type 'done'): ");
            string name = Console.ReadLine();

            if (name.ToLower() == "done")
                break;

            int[] dailySteps = GetValidIntArray("Enter daily steps (7 days, comma-separated): ");
            int[] dailyCalories = GetValidIntArray("Enter daily calories (7 days, comma-separated): ");

            int stepGoal = GetValidInt("Enter step goal: ");
            int calorieGoal = GetValidInt("Enter calorie goal: ");

            try
            {
                users.Add(new UserFitness(name, dailySteps, dailyCalories, stepGoal, calorieGoal));
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        // Generate weekly reports
        Console.WriteLine("\n--- Weekly Fitness Reports ---");
        foreach (var user in users)
        {
            Console.WriteLine($"User: {user.Name}");
            Console.WriteLine($"Average Steps: {user.AverageSteps():F2}");
            Console.WriteLine($"Average Calories: {user.AverageCalories():F2}");
            Console.WriteLine($"Best Day for Steps: {user.BestDay()}");
            Console.WriteLine($"On Track: {user.OnTrack()}");
            Console.WriteLine("--------------------");
        }

        // Search for a user by name (case-insensitive)
        Console.Write("Enter a user name to search for (case-insensitive): ");
        string searchName = Console.ReadLine();
        UserFitness foundUser = users.FirstOrDefault(u => u.Name.ToLower() == searchName.ToLower());

        if (foundUser != null)
        {
            Console.WriteLine("\n--- User Found ---");
            Console.WriteLine($"User: {foundUser.Name}");
            Console.WriteLine($"Average Steps: {foundUser.AverageSteps():F2}");
            Console.WriteLine($"Average Calories: {foundUser.AverageCalories():F2}");
            Console.WriteLine($"Best Day for Steps: {foundUser.BestDay()}");
            Console.WriteLine($"On Track: {foundUser.OnTrack()}");
            Console.WriteLine("--------------------");
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }

    static int[] GetValidIntArray(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            string[] values = input.Split(',');

            if (values.Length != 7)
            {
                Console.WriteLine("Please enter exactly 7 values, separated by commas.");
                continue;
            }

            int[] intArray = new int[7];
            bool isValid = true;

            for (int i = 0; i < 7; i++)
            {
                if (!int.TryParse(values[i].Trim(), out intArray[i]))
                {
                    Console.WriteLine("Invalid input. Please enter integers only.");
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                return intArray;
            }
        }
    }

    static int GetValidInt(string prompt)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            Console.WriteLine("Invalid input. Please enter an integer.");
        }
    }
}
