using System;
using System.Text;

class Program
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());
        StringBuilder sb = new StringBuilder();

        for (int test = 0; test < t; test++)
        {
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                int a = i + 1;
                int b = 3 * n - 2 * i - 1;
                int c = 3 * n - 2 * i;
                sb.Append(a).Append(' ').Append(b).Append(' ').Append(c).Append(' ');
            }

            if (n > 0)
                sb.Length--;
            sb.AppendLine();
        }
        Console.Write(sb.ToString());
    }
}