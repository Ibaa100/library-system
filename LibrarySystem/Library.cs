namespace LibrarySystem
{
    internal class Library
    {
        public Book[] Books { get; set; }
        public Member[] Members { get; set; }
        public Transaction[] Transactions { get; set; }
        public static int TotalBorrowedBooks { get; set; } = 0;
        private int bookIndex = 0;
        private int memberIndex = 0;
        private int transactionIndex = 0;
        public Library(int bSize, int mSize, int tSize)
        {
            Books = new Book[bSize];
            Members = new Member[mSize];
            Transactions = new Transaction[tSize];

        }
        public void AddBook(Book book)
        {
            Books[bookIndex++] = book;
        }
        public void AddMember(Member member)
        {
            Members[memberIndex++] = member;
        }
        public void PrintTransactions()
        {
            for (int i = 0; i < transactionIndex; i++)
                Transactions[i].Display();
        }
        public Book FindBook(int id)
        {
            for(int i=0;i < bookIndex; i++)
                if (Books[i].Id== id)
                    return Books[i];
                
            return null;
        }
        public Member FindMember(int id)
        {
            for( int i=0; i<memberIndex;i++)
                if (Members[i].Id == id)
                    return Members[i];
                
            return null;


        }
        public void BorrowBook(int memberId, int bookId)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m != null && b != null && !b.IsBorrowed)
            {
                m.BorrowBook(b);
                Transactions[transactionIndex++] =
                    new Transaction(transactionIndex, b.Title, m.Name, TransactionType.Borrow);
            }
            else
            {
                Console.WriteLine("Cannot borrow!");
            }
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m != null && b != null)
            {
                m.ReturnBook(b);

                double fine = m.CalculateFine(daysLate);
                Console.WriteLine("Fine = " + fine);

                Transactions[transactionIndex++] =
                    new Transaction(transactionIndex, b.Title, m.Name, TransactionType.Return);
            }
            else
            {
                Console.WriteLine("Error!");
            }
        }

    }
}
