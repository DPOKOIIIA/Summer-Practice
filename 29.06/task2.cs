using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());
        List<int> results = new List<int>();

        for (int test = 0; test < t; test++)
        {
            string[] parts = Console.ReadLine().Split();
            int[] a = new int[7];
            for (int i = 0; i < 7; i++)
                a[i] = int.Parse(parts[i]);

            int sum = a.Sum();
            int max = a.Max();
            int answer = 2 * max - sum;
            results.Add(answer);
        }
        Console.WriteLine(string.Join("\n", results));
    }
}