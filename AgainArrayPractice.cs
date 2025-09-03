using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25261101130006
{
    class AgainArrayPractice
    {
        public static void Main(string[] a)
        {
            int[] array = new int[5];

            Console.WriteLine("Enter 5 array elemets : ");
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Convert.ToInt32(Console.ReadLine());

            }

            //Console.WriteLine("Entered 5 array elemets : ");
            //for (int i = 0; i < array.Length; i++)
            //{
            //    Console.WriteLine($"{i} element : " + array[i]);
            //}


            // following is second program :
            //it is about search elemet from array

            Console.WriteLine("Entered array elemets are : ");
            foreach (int i in array)
            {
                Console.Write(i + ", ");
            }

            Console.Write("Enter element for search : ");
            int search = Convert.ToInt32(Console.ReadLine());

            int flag = 0;

            foreach (int i in array)
            {
                if (i == search)
                {
                    flag = 1;
                    break;
                }
            }

            if (flag == 1)
            {
                Console.WriteLine("Element found in array");
            }
            else
                Console.WriteLine("Element not found in array");
        }

    }
}
