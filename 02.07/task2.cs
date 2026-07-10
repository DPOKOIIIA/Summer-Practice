using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
class Program
{
    const long MOD = 1000000007;
    static void Main()
    {
        string[] firstline = Console.ReadLine().Split();
        int l = int.Parse(firstline[0]);
        int r = int.Parse(firstline[1]);


        long[] dp = new long[r + 1];
        dp[1] = 1;

        for (int i = 1; i <= r; i++)
        {
            if (dp[i] == 0) continue;
            for (int j = 2 * i;j <= r; j += i)
            {
                dp[j] = (dp[j] + dp[i]) % MOD;
            }
        }
        long answer = 0;
        for (int i = l; i <= r; i++)
        {
            answer = (answer + dp[i]) % MOD;
        }
        Console.WriteLine(answer);
    }
}