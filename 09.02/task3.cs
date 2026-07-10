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

        while (t-- > 0)
        {
            string[] nk = reader.ReadLine().Split();
            int n = int.Parse(nk[0]);
            long k = long.Parse(nk[1]);

            string[] parts = reader.ReadLine().Split();
            long[] a = new long[n];
            for (int i = 0; i < n; i++)
                a[i] = long.Parse(parts[i]);

            int L = 0, R = n - 1;
            bool nextIsLeft = true;
            int sunk = 0;

            while (L <= R && k > 0)
            {
                if (L == R)
                {
                    if (k >= a[L]) sunk++;
                    break;
                }

                long needL = a[L];
                long needR = a[R];
                long attacksToSink;
                bool leftSinks;

                if (nextIsLeft)
                {
                    if (needL <= needR)
                    {
                        attacksToSink = 2 * needL - 1;
                        leftSinks = true;
                    }
                    else
                    {
                        attacksToSink = 2 * needR;
                        leftSinks = false;
                    }
                }
                else
                {
                    if (needR <= needL)
                    {
                        attacksToSink = 2 * needR - 1;
                        leftSinks = false;
                    }
                    else
                    {
                        attacksToSink = 2 * needL;
                        leftSinks = true;
                    }
                }

                if (k < attacksToSink)
                    break;

                k -= attacksToSink;
                sunk++;

                if (leftSinks)
                {
                    long hitsOnRight = nextIsLeft ? needL - 1 : needL;
                    a[R] -= hitsOnRight;
                    L++;
                    nextIsLeft = false;
                }
                else
                {
                    long hitsOnLeft = nextIsLeft ? needR : needR - 1;
                    a[L] -= hitsOnLeft;
                    R--;
                    nextIsLeft = true;
                }
            }

            sb.AppendLine(sunk.ToString());
        }

        writer.Write(sb);
    }
}