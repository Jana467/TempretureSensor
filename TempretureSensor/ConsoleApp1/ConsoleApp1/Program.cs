
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Senor senor = new Senor();
            Display display=new Display();
            senor.SenorChanged += display.ShowTmp;
            Alarm alarm = new Alarm(20);
            senor.SenorChanged += alarm.Firealarm;
            while (true)
            {
            Console.WriteLine("Welcome to our Tempreture Senor");
            Console.WriteLine("1-Please Enter the Tempreture");
            Console.WriteLine("2-Set the Alarm Value");
            Console.WriteLine("3-Exit");
            var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("1-Please Enter the Tempreture in degrees");
                        var tmp = Console.ReadLine();
                        int newtmp=int.Parse(tmp);
                        senor.changeTmp(newtmp);
                        break;
                    case "2":
                        Console.WriteLine("1-Please Enter the Tempreture value for the alarm");
                        var alarmValue = int.Parse(Console.ReadLine());
                        alarm.SetalarmValue(alarmValue);
                        Console.WriteLine($"Alarm Value set to {alarmValue} C");
                        break;
                    case "3":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid Choice. Please try again.");
                        break;
                }
            }
        }
    }
}
