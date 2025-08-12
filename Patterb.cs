using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25261101130006
{
    class Patterb
    {
        static void Main(String[] args)
        {
            int num = 6;
            int term = 4;
            int sum = 0;
            int num2 = 0;

            for(int i = 1; i <= term; i++)
            {
                num2 = num2 * 10 + num; // 5,55,555,5555
                sum += num2;


                if(i == term)
                {
                    Console.WriteLine(num2);
                }
                else
                {
                    Console.Write(num2 + " + ");
                }    
            }
            Console.WriteLine("sum : " + sum);

            //next program is : 567891 sum=36
        }
    }
}
