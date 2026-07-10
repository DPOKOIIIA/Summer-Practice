using System;
using System.IO;

class Program
{
    static void Main()
    {
        using var sr = new StreamReader(Console.OpenStandardInput());
        using var sw = new StreamWriter(Console.OpenStandardOutput());

        int t = int.Parse(sr.ReadLine());
        while (t-- > 0)
        {
            int n = int.Parse(sr.ReadLine());
            int[] parent = new int[n + 1];
            string[] parts = sr.ReadLine().Split();
            for (int i = 2; i <= n; i++)
                parent[i] = int.Parse(parts[i - 2]);

            string s = sr.ReadLine();

            int[] white = new int[n + 1];
            int[] black = new int[n + 1];

            for (int i = 1; i <= n; i++)
            {
                if (s[i - 1] == 'W')
                    white[i] = 1;
                else
                    black[i] = 1;
            }

            for (int i = n; i >= 2; i--)
            {
                int p = parent[i];
                white[p] += white[i];
                black[p] += black[i];
            }

            int balanced = 0;
            for (int i = 1; i <= n; i++)
            {
                if (white[i] == black[i])
                    balanced++;
            }

            sw.WriteLine(balanced);
        }
    }
}