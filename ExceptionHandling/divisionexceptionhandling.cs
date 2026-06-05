
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    internal class divisionexceptionhandling
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("enter a number:");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("enter another number:");
                int b = Convert.ToInt32(Console.ReadLine());

                int div = a / b;
                Console.WriteLine("the result is: {0}", div);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("you have entered an invalid number");
                Console.WriteLine(ex.Message);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("you cannot divide by zero");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("an error occurred");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("thank you for using the division calculator");
            }
        }
    }
}