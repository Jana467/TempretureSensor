using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Display
    {
        public void ShowTmp(object? sender,TempArgs tempargs)
        {
            Console.WriteLine($"New tempreture is {tempargs.tmp}");
        }
    }
}
