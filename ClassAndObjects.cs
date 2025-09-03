using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25261101130006
{
    class Employees
    {
        int id;
        string name;
        string city;
        string designation;
        int salary;
        int bonus;
        int gs;

        public void GetData(int id, string name, string city, string designation, int salary, int bonus)
        {
            this.id = id;
            this.name = name;
            this.city = city;
            this.designation = designation;
            this.salary = salary;
            this.bonus = bonus;
        }

        public void ClaculateSalary()
        {
            gs = salary + bonus;
        }

        public void Display()
        {
            Console.WriteLine("ID     : " + id);
            Console.WriteLine("Name   : " + name);
            Console.WriteLine("City   : " + city);
            Console.WriteLine("Post   : " + designation);
            Console.WriteLine("Salary : " + salary);
            Console.WriteLine("Bonus  : " + bonus);
            Console.WriteLine("GS     : " + gs);
        }
    }
    class ClassAndObjects
    {
        public static void Main(string[] args)
        {
            Employees e = new Employees();

            string name, city, post;
            int id, salary, bonus;
            
            Console.Write("ID : ");
            id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Name : ");
            name = Console.ReadLine();
            
            Console.Write("City : ");
            city = Console.ReadLine();

            Console.Write("Position : ");
            post = Console.ReadLine();


        }
    }
}
