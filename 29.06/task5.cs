using System;
using System.IO;

class Program
{
    const int MaxNodes = 300000 * 30 + 5;
    static int[] trie = new int[MaxNodes * 2];
    static int nodeCount;

    static void Insert(int num)
    {
        int node = 0;
        for (int bit = 29; bit >= 0; bit--)
        {
            int b = (num >> bit) & 1;
            int idx = node * 2 + b;
            if (trie[idx] == -1)
            {
                trie[idx] = nodeCount;
                trie[nodeCount * 2] = -1;
                trie[nodeCount * 2 + 1] = -1;
                nodeCount++;
            }
            node = trie[idx];
        }
    }

    static int MaxXor(int num)
    {
        int node = 0;
        int result = 0;
        for (int bit = 29; bit >= 0; bit--)
        {
            int b = (num >> bit) & 1;
            int desired = 1 - b;
            int idxDesired = node * 2 + desired;
            if (trie[idxDesired] != -1)
            {
                result |= (1 << bit);
                node = trie[idxDesired];
            }
            else
            {
                node = trie[node * 2 + b];
            }
        }
        return result;
    }
    static void Main()
    {
        using var sr = new StreamReader(Console.OpenStandardInput());
        using var sw = new StreamWriter(Console.OpenStandardOutput());
        int t = int.Parse(sr.ReadLine());
        while (t-- > 0)
        {
            int n = int.Parse(sr.ReadLine());
            var parts = sr.ReadLine().Split();
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
                a[i] = int.Parse(parts[i]);

            if (n == 2)
            {
                sw.WriteLine(a[0] ^ a[1]);
                continue;
            }
            nodeCount = 1;
            trie[0] = -1;
            trie[1] = -1;

            foreach (int num in a)
                Insert(num);

            int maxAns = 0;
            foreach (int num in a)
            {
                int cur = MaxXor(num);
                if (cur > maxAns) maxAns = cur;
            }
            sw.WriteLine(maxAns);
        }
    }
}