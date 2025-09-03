using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25261101130006
{
    class SortingOfArray
    {
        public static void Main(string[] s)
        {
            int[] ary = new int[5];

            Console.WriteLine("Enter 5 array elements : ");
            for(int i = 0; i < ary.Length; i++)
            {
                ary[i] = Convert.ToInt32(Console.ReadLine());
            }

            int temp;

            for(int i = 0; i < ary.Length; i++)
            {
                for(int j = i + 1; j < ary.Length; j++)
                {
                    if(ary[i] > ary[j])
                    {
                        temp = ary[j];
                        ary[j] = ary[i];
                        ary[i] = temp;
                    }
                }
            }

            Console.WriteLine("Sorted array : ");

            foreach (int i in ary)
                Console.Write(i + ", ");
        }
    }
}
