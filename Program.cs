using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace Task_Lec3
{
    class Book
    {
        public int BookID;
        public string BookTitle;
        public string BookAuthor;
        public string ISBN;
        public bool Availability;
        public Book(int bookID, string bookTitle, string bookAuthor, string iSBN, bool availability)
        {
            this.BookID = bookID;
            this.BookTitle = bookTitle;
            this.BookAuthor = bookAuthor;
            this.ISBN = iSBN;
            this.Availability = availability;
        }
    }
    class Library
    {
        List<Book> Books = new List<Book>();
        public void AddBook(Book book)
        {
            Books.Add(book);
        }
        public Book SearchByBookTitle(String BookName)
        {
            string temp = BookName;
            int i = 0;
            bool sign = true;
            while (i < Books.Count)
            {
                if (BookName == Books[i].BookTitle)
                {
                    sign = true;
                    i++;
                    break;
                }
                else
                {
                    sign = false;
                }
                i++;
            }
            if (sign) 
                return Books[i - 1];
            else 
                return null; 


        }
        public void BorrowBook(Book BookToBorrow)
        {
            BookToBorrow.Availability = false;
        }
        public void ReturnBook(Book BookToReturn)
        {
            BookToReturn.Availability = true;
        }
        public void ShowBook(Book book)
        {
           
                Console.Write("\nBook Id" + "  ");
                Console.Write("Book Title" + "  ");
                Console.Write("Author" + "  ");
                Console.Write("ISBN" + "  ");
                Console.Write("Availability" + "  \n");
                Console.Write(book.BookID + "        ");
                Console.Write(book.BookTitle + "  ");
                Console.Write(book.BookAuthor + "  ");
                Console.Write(book.ISBN + "  ");
                Console.Write(book.Availability + "  \n");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Library lib1 = new Library();
            lib1.AddBook(new Book(1, "AC Machines", "Dr.Bahaa", "Issue 7", true));
            lib1.AddBook(new Book(2, "DC Machines", "Ahmed", "Issue 2", true));
            lib1.AddBook(new Book(3, "Basic of Mathmatics", "Azab", "Issue3", false));
            lib1.AddBook(new Book(4, "Basic of Programing", "Kamel", "Issue 11", true));
            lib1.AddBook(new Book(5, "basic of mechanics", "Salah", "Issue 9", true));
            lib1.AddBook(new Book(6, "basic of Electronics", "Kareem", "Issue 5", true));
            void program()
            {
                Console.WriteLine("=================================================================");
                Console.WriteLine("Insert the book you want to search: ");
                Book BookFound = lib1.SearchByBookTitle(Console.ReadLine());
                if (BookFound != null)
                {
                    lib1.ShowBook(BookFound);
                    if (BookFound.Availability)
                    {
                        Console.WriteLine("\nThe book is available , do you want to borrow? [y/n]\n");
                        String BorrowStatus = Console.ReadLine();
                        if (BorrowStatus == "y")
                        {
                            lib1.BorrowBook(BookFound);
                            lib1.ShowBook(BookFound);
                        }
                        else if (BorrowStatus == "n")
                            Console.WriteLine("Good Bye");
                        else
                            Console.WriteLine("Wrong letter");
                    }
                    else
                    {
                        Console.WriteLine("Book is already borrowed, do you want to return it? [y/n]");
                        String ReturnStatus = Console.ReadLine();
                        if (ReturnStatus == "y")
                        {
                            lib1.ReturnBook(BookFound);
                            lib1.ShowBook(BookFound);
                        }
                        else if (ReturnStatus == "n")
                            Console.WriteLine("Good Bye");
                        else
                            Console.WriteLine("Wrong letter");
                    }


                }
                else
                {
                    Console.WriteLine("Book Not Found!");
                }
                Console.WriteLine("Do you want Continue please enter [y/n]");
                string repeat = Console.ReadLine();
                if (repeat == "y")
                {
                    program();
                }
            }
            program();
        }
    }
}