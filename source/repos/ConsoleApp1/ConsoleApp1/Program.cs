using System;
using System.Net.Security;
namespace ConsoleApp1
{ 

    public class MyClass
        {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World");
            //string day="Sunday";
            //switch (day)
            //{
            //    case "Sunday" : Console.WriteLine("Its Holiday");
            //                     break;
            //    default :
            //        Console.WriteLine("Its Holiday");
            //        break;


            //Prime Number
            //int num = int.Parse(Console.ReadLine());
            //bool isPrime = true;
            //if (num == 0 || num == 1)
            //{
            //    Console.WriteLine("Not Prime Number");
            //}
            //else {
                
            //    for (int i = 2; i <= num / 2; i++)
            //    {
            //        if (num % i == 0)
            //        { 
            //        isPrime = false;
            //            break;
            //        }
            //    }
            //    if (isPrime)
            //    {
            //        Console.WriteLine($"{num} is Prime");
            //    }
            //    else {
            //        Console.WriteLine($"{num} is not Prime");
            //    }

            //}

            //Exception Handling
            try
            {
                int a = int.Parse(Console.ReadLine());
                int b = int.Parse(Console.ReadLine());
                int c = a+b;
                Console.WriteLine(c);
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }
        }

}
}