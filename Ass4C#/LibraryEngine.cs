using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass4C_
{

    #region User Defined Delegate

    //public delegate string fPtr(Book B);

    //public class LibraryEngine
    //{

    //    public static void ProcessBooks(List<Book> bList , fPtr fPtr)
    //    {
    //        foreach (Book B in bList)
    //        {
    //            Console.WriteLine(fPtr(B));
    //        }
    //    }
    //}
    #endregion

    #region Built-IN
    //public class LibraryEngine
    //{

    //    public static void ProcessBooks(List<Book> bList, Func<Book,string> fPtr)
    //    {
    //        foreach (Book B in bList)
    //        {
    //            Console.WriteLine(fPtr(B));
    //        }
    //    }
    //}
    #endregion

    #region Anonymous Method (GetISBN)

    public delegate string fPtr(Book B);
    public class LibraryEngine
    {

        public static void ProcessBooks(List<Book> bList, fPtr fPtr)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }
    #endregion





}
