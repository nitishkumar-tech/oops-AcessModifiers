using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    public class Empdata
    {
        public int empid = 101;
        public string empname = "kiran";
        public int empage = 34;
        public string cmpanyloc = "hyderabad";

        public void empdisplay()
        {
            Console.WriteLine($"employee id is {empid} employee name is {empname} employee age is {empage} companylocation is {cmpanyloc}");
        }
    }
}
