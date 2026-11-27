using System;

namespace LibraryAssignment
{
    class LibraryMethods
    {
        #region Q3
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        #endregion

        #region Q4
        public static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
        #endregion

        #region Q10 and Q11
        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine(title + " - " + pages + " pages");
        }
        #endregion

        #region Q12
        public static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        #endregion
    }
}
