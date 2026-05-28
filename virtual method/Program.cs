using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace virtual_method
{
    class myclass
    {
        public void display()
        {
            Console.WriteLine("Welcome to OOPS");
        }
        public virtual void show()
        {
            Console.WriteLine("show is calling");
        }
    }
    class dc : myclass
    {
        public void message()
        {
            Console.WriteLine("message is calling");
        }
        public override void show()
        {
            Console.WriteLine("this is overriden method");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            obj.display();
            obj.show();
            dc objdc = new dc();
            objdc.message();
            objdc.show();
        }
    }
}
