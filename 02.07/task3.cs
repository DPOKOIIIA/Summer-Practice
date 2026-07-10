using System;

class Program
{
    const long MOD = 1000000007;

    static void Main()
    {
        string[] first = Console.ReadLine().Split();
        int n = int.Parse(first[0]);
        int m = int.Parse(first[1]);
        int k = int.Parse(first[2]);

        bool[,] danger = new bool[n + 1, m + 1];

        for (int i = 0; i < k; i++)
        {
            string[] coords = Console.ReadLine().Split();
            int x = int.Parse(coords[0]);
            int y = int.Parse(coords[1]);
            danger[x, y] = true;
        }

        long[,] dp = new long[n + 1, m + 1];
        dp[0, 0] = danger[0, 0] ? 0 : 1;

        for (int i = 0; i <= n; i++)
        {
            for (int j = 0; j <= m; j++)
            {
                if (i == 0 && j == 0) continue;
                if (danger[i, j])
                {
                    dp[i, j] = 0;
                    continue;
                }

                long fromUp = (i > 0) ? dp[i - 1, j] : 0;
                long fromLeft = (j > 0) ? dp[i, j - 1] : 0;
                dp[i, j] = (fromUp + fromLeft) % MOD;
            }
        }

        Console.WriteLine(dp[n, m]);
    }
}