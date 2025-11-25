using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Alarm
    {
        private int AlarmValue { get; set; }
        public Alarm(int value)
        {
            AlarmValue = value;
        }
        public void SetalarmValue(int newalarmValue)
        {
             AlarmValue = newalarmValue;
        }
        public void Firealarm(object? sender,TempArgs tmpargs)
        {
            if(AlarmValue < tmpargs.tmp)
            {
                Console.WriteLine("Please take care your tempreture is greater than the normal ");
            }
        }
    }
}
