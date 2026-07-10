using System;
using System.Text;

class Program
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());
        StringBuilder output = new StringBuilder();

        for (int i = 0; i < t; i++)
        {
            string[] input = Console.ReadLine().Split();
            int n = int.Parse(input[0]);
            int a = int.Parse(input[1]);
            int b = int.Parse(input[2]);

            int costSingle = n * a;
            int costPromo = (n / 2) * b + (n % 2) * a;

            int minCost = Math.Min(costSingle, costPromo);
            output.AppendLine(minCost.ToString());
        }

        Console.Write(output);
    }
}