using System;

class Program
{
    const int MOD = 1000000007;

    static void Main()
    {
        int N = int.Parse(Console.ReadLine().Trim());
        int[] dp = new int[N + 1];
        dp[0] = 1;

        for (int i = 1; i <= N; i++)
            for (int x = N; x >= i; x--)
                dp[x] = (dp[x] + dp[x - i]) % MOD;

        Console.WriteLine(dp[N]);
    }
}