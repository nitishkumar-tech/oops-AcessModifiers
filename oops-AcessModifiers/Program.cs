using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee;
using publicacess;
namespace oops_AcessModifiers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            student obj=new student();
            Console.WriteLine("student id is " + obj.id);
            Console.WriteLine("student name is" + obj.name);
            Console.WriteLine("student age is " + obj.age);
            obj.display();

            Console.WriteLine();

            Empdata obj1 =new Empdata();
            Console.WriteLine("employee id is " + obj1.empid);
            Console.WriteLine("employee name is" + obj1.empname);
            Console.WriteLine("employee age is " + obj1.empage);
            Console.WriteLine("company location is " + obj1.cmpanyloc);
            obj1.empdisplay();

        }
    }
}
