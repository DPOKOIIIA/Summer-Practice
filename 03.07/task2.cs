using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            var nk = Console.ReadLine().Split();
            int n = int.Parse(nk[0]);
            int k = int.Parse(nk[1]);
            var a = Console.ReadLine().Split().Select(int.Parse).ToArray();

            int max = a.Max();

            long answer = 2L * n - 2L * max - k + 1;
            Console.WriteLine(answer);
        }
    }
}