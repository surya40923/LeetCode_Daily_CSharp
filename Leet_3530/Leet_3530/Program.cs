using System.Numerics;

namespace Leet_3530
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter n : ");int n = int.Parse(Console.ReadLine());
            Console.Write("Enter edges : ");string edge = Console.ReadLine();
            int[][] edges = edge.Trim('[',']').Split("],[")
                .Select(x => x.Trim('[',']').Split(",").Select(int.Parse).ToArray())
                .ToArray();
            Console.Write("Enter score : ");string scores = Console.ReadLine();
            int[] score = scores.Trim('[',']').Split(",").Select(int.Parse).ToArray();
            Console.Write("Output : " + MaxProfit(n,edges,score));
        }

        public static int MaxProfit(int n, int[][] edges, int[] score)
        {
            int[] pre = new int[n];
            foreach(int[] e in edges) pre[e[1]] |= (1 << e[0]);

            int[] f = new int[1 << n];
            Array.Fill(f, -1);
            f[0] = 0;

            for (int s = 0; s < (1 << n); s++)
            {
                if (f[s] == -1) continue;
                int pos = BitOperations.PopCount((uint)s) + 1;
                for (int v = 0; v < n; v++)
                {
                    if (((s >> v) & 1) == 0 && (s & pre[v]) == pre[v])
                    {
                        int nxt = s | (1 << v);
                        f[nxt] = Math.Max(f[nxt], f[s] + pos * score[v]);
                    }
                }
            }
            return f[(1 << n) - 1];
        }
    }
}
