using System;

class Program
{
    static int n;
    static int[,] canSit;
    static long[,] memo;

    static void Main()
    {
        n = int.Parse(Console.ReadLine());
        canSit = new int[n, n];
        for (int i = 0; i < n; i++)
        {
            string[] line = Console.ReadLine().Split();
            for (int j = 0; j < n; j++)
                canSit[i, j] = int.Parse(line[j]);
        }

        if (n == 1)
        {
            Console.WriteLine(1);
            return;
        }

        int masks = 1 << n;
        memo = new long[masks, n];
        for (int i = 0; i < masks; i++)
            for (int j = 0; j < n; j++)
                memo[i, j] = -1;

        long answer = 0;
        for (int start = 0; start < n; start++)
        {
            answer += Count(1 << start, start);
        }

        Console.WriteLine(answer);
    }

    static long Count(int mask, int last)
    {
        if (mask == (1 << n) - 1)
            return 1;

        if (memo[mask, last] != -1)
            return memo[mask, last];

        long total = 0;
        for (int next = 0; next < n; next++)
        {
            if ((mask & (1 << next)) == 0 && canSit[last, next] == 1)
            {
                total += Count(mask | (1 << next), next);
            }
        }

        memo[mask, last] = total;
        return total;
    }
}