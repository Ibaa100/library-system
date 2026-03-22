using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public bool IsBorrowed { get; set; }
        public Book(int id, string title, string author, double price)
        {
            Id = id;
            Title = title;
            Author = author;
            Price = price;
            IsBorrowed = false;
        }
        public void display()
        {
            Console.WriteLine($"Id is : {Id}");
            Console.WriteLine($"Title of book is : {Title}");
            Console.WriteLine($"By: {Author}");
            Console.WriteLine($"price of book is : {Price} $");
            Console.WriteLine(IsBorrowed ? "Borrowed : Yes" : "Borrowed : No");
        }
    }
}