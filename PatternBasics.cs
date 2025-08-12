using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25261101130006
{
    class PatternBasics
    {
        static void Main(string[] s)
        {
            //int n = 5;
            //for(int i = 0; i < n; i++)
            //{
            //    for(int j = 0; j < i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //for(int i = 1; i <= 5; i++)
            //{
            //    for(int j = 1; j<=i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //int num = 1;
            //for (int i = 1; i <= 5; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write(num + " " );
            //        num++;
            //    }
            //    Console.WriteLine();
            //}

            int count = 1;
            for(int i = 0; i < 5; i++)
            {
                if(i%2 == 0)
                {
                    for(int j = 0; j <= i; j++)
                    {
                        Console.Write(count++ + " ");
                    }
                }

                else
                {
                    for(int j = count+i; j >= count; j--)
                    {
                        Console.Write(j + " ");
                    }
                    count = count + i + 1;
                }

                Console.WriteLine();
            }
            
        }
    }
}
