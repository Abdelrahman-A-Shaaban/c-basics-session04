
using System;

namespace Task
{
    class Book
    {
        public string Title { get; set; }
        public int Pages { get; set; }
    }

    internal class Program
    {
        #region Question 1
        /*
        static void Main(string[] args)
        {
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
        }
        */
        #endregion

        #region Question 2
        /*
        static void Main(string[] args)
        {
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);
        }
        */
        #endregion

        #region Question 3
        /*
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        static void Main(string[] args)
        {
            PrintWelcomeMessage();
        }
        */
        #endregion

        #region Question 4
        /*
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        static void Main(string[] args)
        {
            PrintBookTitle("Clean Code");
        }
        */
        #endregion

        #region Question 5
        /*
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }

        static void Main(string[] args)
        {
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);

            // Expect: 400
            // Why? Because the method modifie the local copy of 'pages',not the original one in Main.
        }
        */
        #endregion

        #region Question 6
        /*
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5.0;
        }

        static void Main(string[] args)
        {
            double[] pricesArray = { 25.5, 40.0 };
            ApplyDiscount(pricesArray);
            Console.WriteLine(pricesArray[0]);

            // Expect: 20.5
            // Why? Because arrays are reference types,
            // the method modifies the contents inside the array instance.
        }
        */
        #endregion

        #region Question 7
        /*
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        static void Main(string[] args)
        {
            int refPages = 400;
            AddBonusPagesByRef(ref refPages);
            Console.WriteLine(refPages);

            // Expect: 450
            // Why? Because the 'ref' keyword is used.
        }
        */
        #endregion

        #region Question 8
        /*
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        static void Main(string[] args)
        {
            double[] targetPrices = { 1.0, 2.0 };
            ReplaceArray(ref targetPrices);
            Console.WriteLine(targetPrices.Length);
        }
        */
        #endregion

        #region Question 9
        /*
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0.0;
            return false;
        }

        static void Main(string[] args)
        {
            if (TryGetPrice("Clean Code", out double foundPrice))
            {
                Console.WriteLine(foundPrice);
            }
        }
        */
        #endregion

        #region Question 10
        /*
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book: {title}, Pages: {pages}");
        }

        static void Main(string[] args)
        {
            PrintBookInfo("OOP");
            PrintBookInfo("C# Basics", 352);
        }
        */
        #endregion

        #region Question 11
        /*
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book: {title}, Pages: {pages}");
        }

        static void Main(string[] args)
        {
            PrintBookInfo(pages: 352, title: "C# Basics");
        }
        */
        #endregion

        #region Question 12
        /*
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }

        static void Main(string[] args)
        {
            PrintAllTitles("C# Basics", "OOP", "Algorithms");
        }
        */
        #endregion
    }
}
