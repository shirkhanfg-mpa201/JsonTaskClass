using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JsonTask2
{
    internal class Post
    {
        public int UserId;
        public int Id { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }

        public bool IsDeleted { get; set; }

        public Post(int userId, int id, string title, string body)
        {
            UserId = userId;
            Id = id;
            Title = title;
            Body = body;
            IsDeleted = false;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Post ID: {Id},");
            Console.WriteLine($"User ID: {UserId}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Body: {Body}");
        }
    }
}
