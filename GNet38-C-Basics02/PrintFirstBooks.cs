using System;
using System.Collections.Generic;
using System.Text;

namespace GNet38_C_Basics02
{
    internal class PrintFirstBooks
    {
        public static void PrintFristBook(string[] book)
        {
            if (book.Length == 0)
            {
                return;
            }
            Console.WriteLine(book[0]);
        }
    }
}
