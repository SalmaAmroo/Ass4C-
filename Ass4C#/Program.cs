namespace Ass4C_
{
    internal class Program
    {
        static void Main(string[] args)
        {  
            
            
            //List<Book> Books = new List<Book>()
            //{ new Book("123", "C# Basics", new string[] { "Salma" }, new DateTime(2020, 5, 1), 150),
            //  new Book("456", "Advanced C#", new string[] { "Salma", "Karim" }, new DateTime(2022, 3, 15), 250)
            //};

            #region UserDefined
            //Console.WriteLine("===================UserDefined=======================");
            //LibraryEngine.ProcessBooks(Books, new fPtr(BookFunctions.GetPrice));
            //LibraryEngine.ProcessBooks(Books, new fPtr(BookFunctions.GetAuthors));
            //LibraryEngine.ProcessBooks(Books, new fPtr(BookFunctions.GetTitle));
            #endregion

            #region Built-IN
            //Console.WriteLine("===================Built-In=======================");
            //Func<Book, string> del1 = BookFunctions.GetPrice;
            //LibraryEngine.ProcessBooks(Books, del1);
            //Func<Book, string> del2 = BookFunctions.GetTitle;
            //LibraryEngine.ProcessBooks(Books, del2);
            //Func<Book, string> del3 = BookFunctions.GetAuthors;
            //LibraryEngine.ProcessBooks(Books, del3);
            #endregion

            #region Anonymous Method (GetISBN)
            //LibraryEngine.ProcessBooks (Books,delegate(Book b)
            //{
            //    return b.ISBN;
            //});
            #endregion

            #region  Lambda Expression(GetPublicationDate)
            //  LibraryEngine.ProcessBooks(Books , (Book b) => b.PublicationDate.ToShortDateString() );
            #endregion




        }
    }
}
