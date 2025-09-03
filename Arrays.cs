using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25261101130006
{
    class Arrays
    {
        public static void Main(string[] s)
        {
            int[] array = new int[5];


            //Console.WriteLine("Firse element : " + array[0]);
            //Console.WriteLine("Second element : " + array[1]);
            //Console.WriteLine("Thied element : " + array[2]);
            //Console.WriteLine("Fourth element : " + array[3]);
            //Console.WriteLine("Fifth element : " + array[4]);

            //for(int i = 0; i<array.Length; i++)
            //{
            //    Console.WriteLine($"{i} element : " + array[i]);
            //}


            //int counter = 1;
            //foreach (int i in array)
            //{
            //    Console.WriteLine($"{counter} element : " + i);
            //    counter++;
            //}


            // Accessing array elements dynamically

            Console.WriteLine("Enter 5 array elements : ");
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Entered 5 array elements : ");
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine($"{i} element : " + array[i]);
            }
        }
    }
}
