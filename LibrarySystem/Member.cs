using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public abstract class Member : IFineCalculator
    {
        public int Id { get; set;}
        public string Name { get; set; }
        public string Phone { get; set; }
        protected Book[] BorrowedBooks;
        protected int BorrowIndex;

        public Member(int id, string name , string phone ,int maxBooks)
        {
            Id = id;
            Name = name;
            Phone = phone;
            BorrowedBooks = new Book[maxBooks];
            BorrowIndex = 0;

        }

       
        public abstract int GetMaxBorrowLimit();
        public void BorrowBook(Book book)
        {
            if (BorrowIndex >= GetMaxBorrowLimit())
            {
                Console.WriteLine("Borrow limit reached !");
                return;
            }
            BorrowedBooks[BorrowIndex++]=book;
            book.IsBorrowed = true;
            Library.TotalBorrowedBooks++;

        }
        public void ReturnBook(Book book)
        {
            for (int i=0;i<BorrowIndex;i++)
            {
                if (BorrowedBooks[i]== book)
                {
                    for (int j=i;j<BorrowIndex-1;j++)
                    {
                        BorrowedBooks[j] = BorrowedBooks[j + 1];
                    }
                    BorrowedBooks[BorrowIndex - 1] = null;
                    BorrowIndex--;
                    book.IsBorrowed = false;
                    Library.TotalBorrowedBooks--;
                    return;

                }
            }

        }

        public double CalculateFine(int daysLate)
        {
            return daysLate * 0.5;
        }

        public static bool operator >(Member m1, Member m2)
        {
            return m1.BorrowIndex > m2.BorrowIndex;
        }

        public static bool operator <(Member m1, Member m2)
        {
            return m1.BorrowIndex < m2.BorrowIndex;
        }

        public static int operator +(Member m1, Member m2)
        {
            return m1.BorrowIndex + m2.BorrowIndex;
        }
    }
}
