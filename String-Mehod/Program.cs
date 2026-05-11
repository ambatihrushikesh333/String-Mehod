using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Mehod
{
    class MyClass
    {
        public void Sting()
        {
            string str = "Hrushikesh";
            Console.WriteLine("My Name is "+str);
        }
        public void Sting1(string s)
        {
            s = "Hrushikesh";
            Console.WriteLine("My Name is "+s);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
            obj.Sting();
            obj.Sting1("Hrushikesh");
             Console.ReadLine();
        }
    }
}
