using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
class Program
{
    const long MOD = 1000000007;
    static void Main()
    {
        string[] firstline = Console.ReadLine().Split();
        int n = int.Parse(firstline[0]);
        int k = int.Parse(firstline[1]);
        int m = int.Parse(firstline[2]);
        bool[] danger = new bool[n + 1];

        if (m > 0)
        {
            string[] secondline = Console.ReadLine().Split();
            for (int i = 0; i < m; i++)
            {
                int point = int.Parse(secondline[i]);
                danger[point] = true;
            }
        }

        long[] dp = new long[n + 1];
        dp[0] = 1;

        for (int i = 1; i <= n; i++)
        {
            if (danger[i])
            {
                dp[i] = 0;
                continue;
            }
            
            long sum = 0;

            for (int j = 1; j <= k && i - j >= 0; j++)
            {
                sum = (sum + dp[i - j]) % MOD;
            }
            dp[i] = sum;
        }

        Console.WriteLine(dp[n]);
    }
}