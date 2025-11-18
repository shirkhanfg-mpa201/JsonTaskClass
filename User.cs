using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace JsonTask2
{
    internal class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Website { get; set; }

        public bool IsDeleted { get; set; }

        public User(int id, string name, string username, string email, string phone, string website)
        {
            Id = id;
            Name = name; UserName = username;
            Email = email; Phone = phone;
            Website = website;


        }
        public void ShowInfo()
        {
            Console.WriteLine($"ID: {Id}\nName:{Name}\nUsername{UserName}\nEmail{Email}\nPhone{Phone}\n{Website}");
        }
    }
}
