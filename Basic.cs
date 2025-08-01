using System;


namespace _25261101130006
{
    class Basic
    {
        static void Main(String[] args)
        {
            Console.WriteLine("Enter A : ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter B : ");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine($"Sum of {a} and {b} is : " + (a + b));

            if (a < b)
            {
                Console.WriteLine($"{a} is samller");
            }
            else
            {
                Console.WriteLine($"{b} is samller");
            }

            //printing intial letter of name using loop
        }
    }
}
