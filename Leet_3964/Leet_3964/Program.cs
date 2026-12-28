namespace Leet_3964
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Lights : ");string s = Console.ReadLine();
            int[] lights = s.Trim('[',']').Split(",").Select(int.Parse).ToArray();
        }

        public static int MinLights(int[] lights)
        {
            int n = lights.Length;

            int[] diff = new int[n];

            for(int i = 0;i < n;i++)
            {
                if (lights[i] > 0)
                {
                    int L = Math.Max(0, i - lights[i]);
                    int R = Math.Min(n - 1, i + lights[i]);

                    diff[L] += 1;
                    if (R + 1 < n)
                        diff[R + 1] -= 1;
                }
            }

            int cumSum = 0;
            int result = 0;

            for (int i = 0; i < n; i++)
            {
                cumSum += diff[i];

                if (cumSum == 0)
                {
                    result++;

                    cumSum += 1;

                    int R = Math.Min(n - 1, i + 2);

                    if (R + 1 < n)
                    {
                        diff[R + 1] -= 1;
                    }
                }
            }
            return result;
        }
    }
}
