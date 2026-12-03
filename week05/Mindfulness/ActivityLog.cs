using System;
using System.IO;

// Saves and loads a simple log file of completed activities.
public static class ActivityLog
{
    private const string FileName = "activity_log.txt";

    public static void Record(string name, int seconds)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm},{name},{seconds}";
        File.AppendAllText(FileName, line + Environment.NewLine);
    }

    public static void Display()
    {
        Console.Clear();
        if (!File.Exists(FileName))
        {
            Console.WriteLine("No activities logged yet.");
            return;
        }

        string[] lines = File.ReadAllLines(FileName);
        Console.WriteLine($"Activities completed: {lines.Length}");
        Console.WriteLine();

        foreach (string line in lines)
        {
            string[] parts = line.Split(',');
            if (parts.Length == 3)
            {
                Console.WriteLine($"{parts[0]} - {parts[1]} ({parts[2]} seconds)");
            }
        }
    }
}
