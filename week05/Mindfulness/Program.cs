using System;

/*
 EXCEEDING REQUIREMENTS
 1. Non-repeating prompts/questions: the PromptPool class never gives the same
    prompt or question twice until every one has been used in the session.
 2. Activity log: every completed activity is saved to activity_log.txt
    (date, activity, duration) and can be viewed from the menu (option 4).
 3. Input validation for the duration (must be a whole number > 0).
 4. Template-method design: the base Activity class runs the common start and
    end flow, so child classes only implement PerformActivity().
*/

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Mindfulness Project.");

        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    new BreathingActivity().Run();
                    break;
                case "2":
                    new ReflectionActivity().Run();
                    break;
                case "3":
                    new ListingActivity().Run();
                    break;
                case "4":
                    ActivityLog.Display();
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    break;
                case "5":
                    running = false;
                    break;
            }
        }
    }
}
