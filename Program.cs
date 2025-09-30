using System;

namespace ConsoleApp24
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter a number");
                double first = Convert.ToDouble(Console.ReadLine());
                double k = Math.Sqrt(first);
                if (first <= 0)
                {
                    string fault = first + "Invalid Number";
                    throw new Exception(fault);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("End of program");
            }
        }

    }
}

