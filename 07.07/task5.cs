using System;

class Program
{
    static void Main()
    {
        var input = Console.ReadLine().Split();
        int N = int.Parse(input[0]);
        int M = int.Parse(input[1]);

        int[,] gold = new int[N + 1, M + 1];
        for (int i = 1; i <= N; i++)
        {
            var line = Console.ReadLine().Split();
            for (int j = 1; j <= M; j++)
                gold[i, j] = int.Parse(line[j - 1]);
        }

        long[,] dp = new long[N + 1, M + 1];
        for (int i = 1; i <= N; i++)
            for (int j = 1; j <= M; j++)
                dp[i, j] = -1;

        dp[1, 1] = gold[1, 1];

        for (int sum = 2; sum <= N + M; sum++)
        {
            for (int i = 1; i <= N; i++)
            {
                int j = sum - i;
                if (j < 1 || j > M) continue;
                if (dp[i, j] == -1) continue;

                long cur = dp[i, j];

                if (i + 2 <= N && j - 1 >= 1)
                    dp[i + 2, j - 1] = Math.Max(dp[i + 2, j - 1], cur + gold[i + 2, j - 1]);

                if (i + 2 <= N && j + 1 <= M)
                    dp[i + 2, j + 1] = Math.Max(dp[i + 2, j + 1], cur + gold[i + 2, j + 1]);

                if (i + 1 <= N && j + 2 <= M)
                    dp[i + 1, j + 2] = Math.Max(dp[i + 1, j + 2], cur + gold[i + 1, j + 2]);

                if (i - 1 >= 1 && j + 2 <= M)
                    dp[i - 1, j + 2] = Math.Max(dp[i - 1, j + 2], cur + gold[i - 1, j + 2]);
            }
        }

        long answer = 0;
        for (int i = 1; i <= N; i++)
            for (int j = 1; j <= M; j++)
                if (dp[i, j] > answer)
                    answer = dp[i, j];

        Console.WriteLine(answer);
    }
}