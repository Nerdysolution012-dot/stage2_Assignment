namespace stage2_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1 – Print Numbers
            // Task 1 – Print Numbers
            //Console.WriteLine("Task 1 – Print Numbers");

            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.Write(i + " ");

            //}
            #endregion

            #region Task 2 – Print Even Numbers
            //Console.WriteLine("Task 2 – Even Numbers");
            //for (int i = 2; i <= 20; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.Write(i + " ");
            //    }

            //}
            //Console.WriteLine();
            #endregion

            #region Task 3 – Print Your Name
            //string name = "Muiz";
            //for (int i = 1; i <=5; i++)
            //{
            //    Console.WriteLine($"{i} {name} ");
            //}

            //Console.WriteLine();
            #endregion

            #region Task 4 – Sum of Numbers

            ////int sum = 0;

            ////for (int i = 1; i <= 10; i++)
            ////{
            ////    sum += i;
            ////}

            ////Console.WriteLine(sum);

            ////Console.WriteLine();

            #endregion

            #region Task 5 – Temperature Checker

            ////Console.WriteLine("Task 5 – Temperature Checker");

            ////int temperature = 35;

            ////if (temperature > 30)
            ////{
            ////    Console.WriteLine("The weather is hot");
            ////}
            ////else
            ////{
            ////    Console.WriteLine("The weather is cool");
            ////}

            ////Console.WriteLine();

            #endregion


            #region Task 6 – Countdown Program



            //for (int i = 10; i >= 1; i--)
            //{
            //    Console.Write(i + " ");
            //}

            //Console.WriteLine("\n");

            #endregion


            #region Task 7 – Multiplication Tables



            int[] tables = { 2, 3, 4, 6 };

            for (int i = 0; i < tables.Length; i++)
            {
                int number = tables[i];

                Console.WriteLine(number + " Times Table");

                for (int j = 1; j <= 12; j++)
                {
                    Console.WriteLine(number + " x " + j + " = " + (number * j));
                }

                Console.WriteLine();
            }

            #endregion

            //Well done. Although you were instructed to create separate files or project for each of the task. But that's fine.
            // Just follow the instructions next time
        }
    }
}
