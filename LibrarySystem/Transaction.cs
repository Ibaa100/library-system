using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Transaction
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }

        public Transaction(int id, string booktitle , string membername, TransactionType type)
        {
            Id = id;
            BookTitle = booktitle;
            MemberName = membername;
            Type = type;
            Date = DateTime.Now;
        }
        public void Display()
        {
            Console.WriteLine($"{Id} -Book is :  {BookTitle} - This transaction by : {MemberName} - Type is : {Type} - At : {Date}");
        }
    }
}
