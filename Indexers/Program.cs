using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 * Conclusion
- In Employee Management, properties handle identity details, while indexers manage attendance records.
- In E‑Commerce, properties handle product details, while indexers manage customer ratings.
- Together, they provide a powerful way to model both single attributes and collections inside a class.
Accessed using a name 
• Encapsulate single attributes (like Name, Age, Price).
• No parameters in ; only  in .
• Can be static or instance members.
• Declared with a name:
Indexers- Accessed using an index/key (e.g., employee[0], product[customerIndex]).
- Encapsulate collections (like Attendance, Ratings, Marks).
- Both get and set use parameters (e.g., int index).
- Must be instance members (cannot be static).
- Declared with this keyword and parameters:
*/
namespace Indexers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee m = new Employee();
            EcommerceProduct p = new EcommerceProduct();
            Console.WriteLine("Enter Employee Name:");
            m.EmpName = Console.ReadLine();
            Console.WriteLine("Enter Employee Age:");
            m.EmpAge = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Product Name:");
            p.ProName = Console.ReadLine();
            p.ProPrice = 1000000;
            Console.WriteLine(".....................................................................");
            Console.WriteLine("Employee Details:");
            Console.WriteLine("Name: " + m.EmpName);
            Console.WriteLine("Age: " + m.EmpAge);
            Console.WriteLine(".........................................");
            Console.WriteLine("Monthly attendance details: ");
            //employee monthly attendance
            m[0] = 100;
            m[1] = 99;
            m[2] = 98;
            m[3] = 100;
            m[4] = 97;
            m[5] = 100;
            m[6] = 96;
            m[7] = 100;
            m[8] = 95;
            m[9] = 100;
            m[10] = 94;
            m[11] = 100;
            Console.WriteLine("January: " + m[0]);
            Console.WriteLine("February: " + m[1]);
            Console.WriteLine("March: " + m[2]);
            Console.WriteLine("April: " + m[3]);
            Console.WriteLine("May: " + m[4]);
            Console.WriteLine("June: " + m[5]);
            Console.WriteLine("July: " + m[6]);
            Console.WriteLine("August: " + m[7]);
            Console.WriteLine("September: " + m[8]);
            Console.WriteLine("October: " + m[9]);
            Console.WriteLine("November: " + m[10]);
            Console.WriteLine("December: " + m[11]);
            Console.WriteLine(".....................................................................");
            Console.WriteLine("Product Details:");
            Console.WriteLine("Name: " + p.ProName);
            Console.WriteLine("Price: " + p.ProPrice);
            Console.WriteLine(".........................................");
            Console.WriteLine("Customer ratings: ");
            //customer product ratings
            p[0] = 5;
            p[1] = 4;
            p[2] = 5;
            p[3] = 3;
            Console.WriteLine("Customer 1: " + p[0]);
            Console.WriteLine("Customer 2: " + p[1]);
            Console.WriteLine("Customer 3: " + p[2]);
            Console.WriteLine("Customer 4: " + p[3]);
            Console.WriteLine(".....................................................................");
        }
    }
    class Employee
    {
        //Properties implementation
        public int EmpAge { get; set; }
        public string EmpName { get; set; }
        //Indexers implementation
        private int[] attendance = new int[12];
        public int this[int index]
        {
            get { return attendance[index]; }
            set { attendance[index] = value; }
        }


    }
    class EcommerceProduct
    {
        //Properties implementation
        public string ProName { get; set; }
        public int ProPrice { get; set; }
        //Indexers implementation
        private int[] Ratings = new int[4];
        public int this[int index]
        {
            get { return Ratings[index]; }
            set { Ratings[index] = value; }
        }
    }
}