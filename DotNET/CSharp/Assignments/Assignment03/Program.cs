using System;

namespace LibraryAssignment
{
    class Program
    {
        static void Main()
        {
            #region Q1
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
            #endregion

            #region Q2
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);
            #endregion

            #region Q3
            LibraryMethods.PrintWelcomeMessage();
            #endregion

            #region Q4
            LibraryMethods.PrintBookTitle("Clean Code");
            #endregion

            #region Q5
            int pages = 400;
            ParameterExamples.AddBonusPages(pages);
            Console.WriteLine(pages); // 400: only a copy changes.
            #endregion

            #region Q6
            double[] bookPrices = { 25.5, 40.0 };
            ParameterExamples.ApplyDiscount(bookPrices);
            Console.WriteLine(bookPrices[0]); // 20.5: same array.
            #endregion

            #region Q7
            ParameterExamples.AddBonusPagesByRef(ref pages);
            Console.WriteLine(pages); // 450: original variable changes.
            #endregion

            #region Q8
            ParameterExamples.ReplaceArray(ref bookPrices);
            Console.WriteLine(bookPrices.Length);
            #endregion

            #region Q9
            double price;
            if (ParameterExamples.TryGetPrice("Clean Code", out price))
            {
                Console.WriteLine(price);
            }
            #endregion

            #region Q10
            LibraryMethods.PrintBookInfo("Clean Code");
            LibraryMethods.PrintBookInfo("Design Patterns", 450);
            #endregion

            #region Q11
            LibraryMethods.PrintBookInfo(pages: 500, title: "Clean Code");
            #endregion

            #region Q12
            LibraryMethods.PrintAllTitles("Clean Code", "Design Patterns", "C# Basics");
            #endregion
        }
    }
}
