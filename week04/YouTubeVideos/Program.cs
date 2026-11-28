using System;
using System.Collections.Generic;

namespace YouTubeVideos
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Video> videos = new List<Video>();

            Video video1 = new Video("Morning Studio Routines & Desk Setup", "Tinashe Tech", 20);
            video1.AddComment(new Comment("Chipo M.", "I bet you have to wake up preety early for this"));
            video1.AddComment(new Comment("Noliya B M.", "This has been very helpful."));
            video1.AddComment(new Comment("Trish C.", "Way to go, break a leg"));
            video1.AddComment(new Comment("Seth R.", "Feeling so confused about everything"));
            videos.Add(video1);

            Video video2 = new Video("Cooking with Tania","Tania Moor", 10);
            video2.AddComment(new Comment("Tatenda Q.", "Ddnt know i could use that sauce in potatoes"));
            video2.AddComment(new Comment("Lovely D.", "Where can i get those big red potatoes"));
            video2.AddComment(new Comment("Rosey F.", "Arent you supposed to be wearing an apron"));
            video2.AddComment(new Comment("Marian L", "Yiu forgot to wash your hands Tania"));
            videos.Add(video2);

            Video video3 = new Video("Early Morning Run","John Steveson ",30 );
            video3.AddComment(new Comment("Ronald S.", "The beauty of fresh morning air is healing"));
            video3.AddComment(new Comment("Ruth W.", "Your smart watch is unique"));
            video3.AddComment(new Comment("Vimbai Z.", "Who films you while you run?"));
            video3.AddComment(new Comment("Mary M", "Those kicks are lit"));
            videos.Add(video3);

            Video video4 = new Video("Winnie The Pooh","Trish Chibira",15);
            video4.AddComment(new Comment("Kutenda R.", "My baby loves Winnie"));
            video4.AddComment(new Comment("Ngoni F.", "Which channel number do you guys air your show"));
            video4.AddComment(new Comment("Margret T.", "I thought winnie was a bear, whats a Pooh?"));
            video4.AddComment(new Comment("Nono M.", "Very interesting piece of art"));
            videos.Add(video4);

            foreach (Video video in videos)
            {
                Console.WriteLine($"Title: {video.GetTitle()}");
                Console.WriteLine($"Author: {video.GetAuthor()}");
                Console.WriteLine($"Length: {video.GetLengthSeconds()}");
                Console.WriteLine($"Comments: {video.GetCommentCount()}");

                foreach (Comment comment in video.GetComments())
                {
                    Console.WriteLine($" - {comment.GetCommentName()}: {comment.GetCommentText()}");
                }
                Console.WriteLine();

            }

        }
    }
}