using System;

class Program
{
    const long MOD = 1000000007;
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int n = int.Parse(input[0]);
        int m = int.Parse(input[1]);

        int[,] gold = new int[n, m];
        for (int i = 0; i < n; i++)
        {
            string[] row = Console.ReadLine().Split();
            for (int j = 0; j < m; j++)
            {
                gold[i, j] = int.Parse(row[j]);
            }
        }

        int[,] dp = new int[n, m];
        dp[0, 0] = gold[0, 0];

        for (int j = 1; j < m; j++)
            dp[0, j] = dp[0, j - 1] + gold[0, j];

        for (int i = 1; i < n; i++)
            dp[i, 0] = dp[i - 1, 0] + gold[i, 0];

        for (int i = 1; i < n; i++)
        {
            for (int j = 1; j < m; j++)
            {
                int max = dp[i - 1, j];
                if (dp[i, j - 1] > max) max = dp[i, j - 1];
                if (dp[i - 1, j - 1] > max) max = dp[i - 1, j - 1];
                dp[i, j] = max + gold[i, j];
            }
        }

        Console.WriteLine(dp[n - 1, m - 1]);
    }
}