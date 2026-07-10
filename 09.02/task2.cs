using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        using var reader = new StreamReader(Console.OpenStandardInput());
        using var writer = new StreamWriter(Console.OpenStandardOutput());
        int t = int.Parse(reader.ReadLine());
        var sb = new StringBuilder();

        for (int test = 0; test < t; test++)
        {
            string[] line1 = reader.ReadLine().Split();
            int n = int.Parse(line1[0]);
            int c = int.Parse(line1[1]);
            int d = int.Parse(line1[2]);

            int N = n * n;
            string[] parts = reader.ReadLine().Split();
            long[] b = new long[N];
            for (int i = 0; i < N; i++)
                b[i] = long.Parse(parts[i]);

            Array.Sort(b);
            long minVal = b[0];

            long[] expected = new long[N];
            int idx = 0;
            for (int i = 0; i < n; i++)
            {
                long rowStart = minVal + (long)i * c;
                for (int j = 0; j < n; j++)
                {
                    expected[idx++] = rowStart + (long)j * d;
                }
            }
            Array.Sort(expected);

            bool ok = true;
            for (int i = 0; i < N; i++)
            {
                if (b[i] != expected[i])
                {
                    ok = false;
                    break;
                }
            }

            sb.AppendLine(ok ? "YES" : "NO");
        }

        writer.Write(sb);
    }
}