using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class TempArgs : EventArgs
    {
        public  int tmp { get; set; }
        public void showtmp(int newtmp)
        {
            tmp = newtmp;
        }
    }
}
