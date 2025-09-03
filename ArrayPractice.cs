using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25261101130006
{
    class ArrayPractice
    {
        public static void Main(string[] a)
        {
            int[] array = new int[5];

            int sum = 0;

            Console.WriteLine("Enter 5 array elemets : ");
            for(int i = 0; i < array.Length; i++)
            {
                array[i] = Convert.ToInt32(Console.ReadLine());

                sum += array[i];
            }

            double average = sum / array.Length;

            Console.WriteLine("Sum of entered array elemets : " + sum);
            Console.WriteLine("Average of entered array elemets : " + average);
        }
    }
}
