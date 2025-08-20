using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDat
{
    internal class Program
    {
        /*
         * WAP to define employee details like Employee id ,Employee name and Employee Salary from end user.
         */
        static void Main(string[] args)
        {
            Console.WriteLine("Enter employee id");
            uint eid=Convert.ToUInt32(Console.ReadLine());
            Console.WriteLine("Enter employee name");
            string ename= Console.ReadLine();
            Console.WriteLine("Enter employee salary");
            double esal=Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Employee id is " + eid);
            Console.WriteLine("Employee name is "+ename);
            Console.WriteLine("Employee salary is "+esal);
        }
    }
}
