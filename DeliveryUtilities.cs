using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    public static class DeliveryUtilities
    {
        public static void PrintSystemTitle(string title = "Smart Delivery Management System")
        {
            Console.WriteLine(title);
            PrintSeparator();
        }
        public static void PrintSeparator()
        {
            Console.WriteLine("========================================");
        }
    }
}
