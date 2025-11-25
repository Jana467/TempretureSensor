using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Senor
    {
        public event EventHandler<TempArgs> SenorChanged;
        private int CurrentTmp { get; set; }
        public void changeTmp(int newtmp)
        {
            CurrentTmp = newtmp;
            SenorChanged(this, new TempArgs() { tmp=newtmp});
        }
    }
}
