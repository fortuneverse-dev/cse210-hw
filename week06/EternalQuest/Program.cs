using System;
using System.Text;

// ============================================================
// W06 - Eternal Quest Program
//
// EXCEEDING REQUIREMENTS (creativity):
//
// 1. 🏆 Achievement Badges - Six digital badges (Faith Builder, Love in
//    Action, Prayer Warrior, Scripture Explorer, Service Champion and
//    Perseverance) unlock automatically when the user records events in the
//    matching category (or finishes a checklist goal). Every goal has a
//    category, and badges are saved and loaded with the goals.
//
// 2. ⭐ Points and Experience (XP) - Score is treated as XP. Players level up
//    every 100 XP and receive a new title (Seeker, Learner, Disciple...),
//    with a progress bar to the next level. A "Quick Activity" menu lets the
//    user earn XP for common activities (daily reflection 10 XP,
//    scripture 15 XP, weekly challenge 25 XP, helping someone 30 XP,
//    group discussion 10 XP, learning module 50 XP).
//
// 3. 🔐 Mystery Challenges - A random challenge (encourage someone, express
//    gratitude, reflect for 10 minutes, find an inspiring scripture, a
//    secret act of kindness) that rewards bonus XP and can help unlock badges.
//
// Also: input validation, and loading never overwrites current data if the
// file is invalid.
// ============================================================15
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");
    
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Welcome to the Eternal Quest!");
        GoalManager manager = new GoalManager();
        manager.Start();
    
    }
}