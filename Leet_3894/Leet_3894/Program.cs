namespace Leet_3894
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Timer : ");int timer = int.Parse(Console.ReadLine());
            Console.Write("Output : " + TrafficSignal(timer));
        }

        public static string TrafficSignal(int timer)
        {
            switch(timer)
            {
                case 0:
                    return "Green";
                case 30:
                    return "Orange";
                case > 30 and <= 90:
                    return "Red";
                default:
                    return"Invalid";
            };

            /*if (timer == 0) return "Green";
            else if (timer == 30) return "Orange";
            else if (timer >= 30 && timer <= 90) return "Red";
            return "Invalid";*/
        }
    }
}
