using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesProgram
{
    public delegate string mydelegate(string message);

    class Program
    {
        static void Main(string[] args)
        {
            mydelegate det = printmessage;
            det("Hello World!"); 
            Console.WriteLine("Your  : "  /*+ messg*/); 
            Console.ReadLine();
        }

        public static string printmessage(string msg)
        {
            Console.WriteLine("Message: " + msg);
            return msg;
        }

    }
}
