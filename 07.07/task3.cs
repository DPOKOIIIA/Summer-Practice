using System;

class Program
{
    static void Main()
    {
        int T = int.Parse(Console.ReadLine());
        while (T-- > 0)
        {
            var line = Console.ReadLine().Split();
            int n = int.Parse(line[0]);
            int m = int.Parse(line[1]);

            int[,] profit = new int[n, m + 1];
            for (int i = 0; i < n; i++)
            {
                var parts = Console.ReadLine().Split();
                for (int j = 1; j <= m; j++)
                    profit[i, j] = int.Parse(parts[j - 1]);
            }

            int[] dp = new int[m + 1];
            for (int i = 1; i <= m; i++)
                dp[i] = -1;
            dp[0] = 0;

            for (int i = 0; i < n; i++)
            {
                for (int w = m; w >= 0; w--)
                {
                    int best = dp[w];
                    for (int j = 1; j <= m; j++)
                    {
                        if (w >= j && dp[w - j] != -1)
                        {
                            int val = dp[w - j] + profit[i, j];
                            if (val > best) best = val;
                        }
                    }
                    dp[w] = best;
                }
            }

            Console.WriteLine(dp[m]);
        }
    }
}