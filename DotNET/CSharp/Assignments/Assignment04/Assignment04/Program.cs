using System;

namespace Assignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            #region Q1 - Private
            // Console.WriteLine(book.password);
            // it does not compile because password is private and can't be used from Main.
            #endregion

            #region Q2 - Internal
            Console.WriteLine(book.copiesInStock);
            // it compiles because it's internal type.
            #endregion

            #region Q3 - Public
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
            #endregion

            #region Q4 - Enum 
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);
            #endregion

            #region Q5 - Enum to Int 
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            #endregion

            #region Q6 - Int Enum
            int genreNumber = 1;
            Console.WriteLine((Genre)genreNumber);
            #endregion

            #region Q7 - String Enum
            Genre genre = Genre.Fiction;
            Console.WriteLine(genre.ToString());
            #endregion

            #region Q8 - Enum Parse
            string genreText = "Science";
            Genre result = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(result);
            #endregion

            #region Q9 - Enum TryParse
            genreText = "Mystery";

            if (!Enum.TryParse(genreText, out Genre parsedGenre))
            {
                Console.WriteLine("Unknown genre"); //lw msh by2bl
            }
            #endregion
        }
    }
}
