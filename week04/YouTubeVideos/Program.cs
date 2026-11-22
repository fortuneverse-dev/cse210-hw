using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("Learning C# in 10 Minutes", "CodeWithMaria", 600);
        video1.AddComment(new Comment("Jean", "Very clear explanation, thank you!"));
        video1.AddComment(new Comment("Sophia", "Can you make one about classes?"));
        video1.AddComment(new Comment("Marc", "Great pace for beginners."));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Top 5 Kitchen Gadgets", "HomeChef", 420);
        video2.AddComment(new Comment("Nadine", "I just ordered the second one!"));
        video2.AddComment(new Comment("Paul", "Is the blender available in Haiti?"));
        video2.AddComment(new Comment("Claire", "Love your kitchen setup."));
        video2.AddComment(new Comment("David", "Please review air fryers next."));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("Morning Workout for Busy Students", "FitLife", 900);
        video3.AddComment(new Comment("Esther", "Did this today and feel great."));
        video3.AddComment(new Comment("Kevin", "Thirty seconds of rest is not enough!"));
        video3.AddComment(new Comment("Lara", "Perfect before class."));
        videos.Add(video3);

        // Video 4
        Video video4 = new Video("Travel Guide: Montreal in 3 Days", "WanderWithAnna", 1260);
        video4.AddComment(new Comment("Michel", "The food tips were so helpful."));
        video4.AddComment(new Comment("Rose", "Adding Old Montreal to my list."));
        video4.AddComment(new Comment("Samuel", "What is the best month to visit?"));
        video4.AddComment(new Comment("Julie", "Beautiful drone shots."));
        videos.Add(video4);

        // Display every video and its comments
        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}