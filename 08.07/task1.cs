using System;

class Program
{
    static int n, k;
    static int[] a;
    static int maxXor = 0;

    static void Main()
    {
        string[] tokens = Console.ReadLine().Split();
        n = int.Parse(tokens[0]);
        k = int.Parse(tokens[1]);
        a = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
        Dfs(0, 0, 0);

        Console.WriteLine(maxXor);
    }

    static void Dfs(int idx, int depth, int cur)
    {
        if (depth == k)
        {
            if (cur > maxXor)
                maxXor = cur;
            return;
        }

        if (n - idx < k - depth)
            return;

        for (int i = idx; i < n; i++)
        {
            Dfs(i + 1, depth + 1, cur ^ a[i]);
        }
    }
}