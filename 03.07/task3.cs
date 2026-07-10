using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            var input = Console.ReadLine().Split();
            int n = int.Parse(input[0]);
            int m = int.Parse(input[1]);
            int k = int.Parse(input[2]);

            List<int> permutation = new List<int>();

            for (int i = n; i >= k; i--)
                permutation.Add(i);

            for (int i = m + 1; i < k; i++)
                permutation.Add(i);

            for (int i = 1; i <= m; i++)
                permutation.Add(i);

            Console.WriteLine(string.Join(" ", permutation));
        }
    }
}