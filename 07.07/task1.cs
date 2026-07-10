using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int N = int.Parse(Console.ReadLine().Trim());
        int[][] triangle = new int[N][];
        for (int i = 0; i < N; i++)
        {
            string[] parts = Console.ReadLine().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            triangle[i] = new int[i + 1];
            for (int j = 0; j <= i; j++)
                triangle[i][j] = int.Parse(parts[j]);
        }
        int[] dp = new int[] { triangle[0][0] };

        for (int i = 1; i < N; i++)
        {
            int[] nextDp = new int[i + 1];
            for (int j = 0; j <= i; j++)
            {
                int best = 0;
                if (j > 0 && dp[j - 1] > best) best = dp[j - 1];
                if (j < i && dp[j] > best) best = dp[j];
                nextDp[j] = best + triangle[i][j];
            }
            dp = nextDp;
        }

        Console.WriteLine(dp.Max());
    }
}