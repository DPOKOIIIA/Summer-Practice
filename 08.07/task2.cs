using System;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[,] c = new int[n, n];
        for (int i = 0; i < n; i++)
        {
            string[] line = Console.ReadLine().Split();
            for (int j = 0; j < n; j++)
                c[i, j] = int.Parse(line[j]);
        }

        if (n == 1)
        {
            Console.WriteLine(0);
            return;
        }

        int totalMasks = 1 << n;
        int INF = 1 << 30;
        int[,] dp = new int[totalMasks, n];
        for (int mask = 0; mask < totalMasks; mask++)
            for (int i = 0; i < n; i++)
                dp[mask, i] = INF;

        dp[1, 0] = 0;

        for (int mask = 1; mask < totalMasks; mask++)
        {
            for (int i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) == 0) continue;
                if (dp[mask, i] == INF) continue;

                for (int j = 0; j < n; j++)
                {
                    if ((mask & (1 << j)) != 0) continue;
                    int nextMask = mask | (1 << j);
                    int newCost = dp[mask, i] + c[i, j];
                    if (newCost < dp[nextMask, j])
                        dp[nextMask, j] = newCost;
                }
            }
        }

        int fullMask = totalMasks - 1;
        int answer = INF;
        for (int i = 1; i < n; i++)
        {
            int total = dp[fullMask, i] + c[i, 0];
            if (total < answer)
                answer = total;
        }

        Console.WriteLine(answer);
    }
}