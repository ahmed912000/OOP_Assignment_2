using System.Numerics;

namespace OOP_Assignment_2
{
    public class LibraryBook
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }

        public LibraryBook[] Books = new LibraryBook[5];

        public LibraryBook()
        {
            Title = string.Empty;
            Author = string.Empty;
            ISBN = string.Empty;
            Year = 0;
            IsAvailable = false;
        }
        public LibraryBook(string Title, string Author, string ISBN, int Year, bool IsAvailable)
        {
            this.Title = Title;
            this.Author = Author;
            this.ISBN = ISBN;
            this.Year = Year;
            this.IsAvailable = IsAvailable;
        }
        public void AddBook(LibraryBook book)
        {
            for(int i =0; i< Books.Length; i++)
            {
                if (Books[i] == null)
                {
                    Books[i] = book;
                    Console.WriteLine($"Book {book.Title} added");
                    return;
                }
            }
            Console.WriteLine("Library is full.");
        }
        public void BorrowBook(string isbn)
        {
            for (int i = 0; i < Books.Length; i++)
            {

                if (Books[i] != null && Books[i].ISBN == isbn && Books[i].IsAvailable)
                {
                    Books[i].IsAvailable = false;
                    Console.WriteLine($"Book {Books[i].Title} borrowed");
                    return;
                }
            }
            Console.WriteLine("Book not available.");
        }
        public void ReturnBook(string isbn)
        {
            for (int i = 0; i < Books.Length; i++)
            {

                if (Books[i] != null && Books[i].ISBN == isbn)
                {
                    Books[i].IsAvailable = true;
                    Console.WriteLine($"Book {Books[i].Title} returned");
                    return;
                }
            }
        }
        public void Display()
        {
            Console.WriteLine($"the title: {Title}, the Author: {Author}, the ISBN: {ISBN}, the year: {Year}, Is available: {(IsAvailable? "yes": "No")}");
        }
        public void FindBook(string title)
        {
            for(int i=0; i< Books.Length; i++)
            {
                if(Books[i] != null && Books[i].Title == title)
                {
                    Books[i].Display();
                    return;
                }
            }
        }
        
        public void ListAvailableBooks()
        {
            for (int i = 0; i < Books.Length; i++)
            {   
                if (Books[i] != null && Books[i].IsAvailable)
                {
                    Books[i].Display();
                }
            }
        }

    }
}
