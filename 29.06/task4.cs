using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static List<int> primes;

    static void GeneratePrimes(int limit)
    {
        bool[] isPrime = new bool[limit + 1];
        for (int i = 2; i <= limit; i++)
            isPrime[i] = true;

        for (int p = 2; p * p <= limit; p++)
        {
            if (isPrime[p])
            {
                for (int multiple = p * p; multiple <= limit; multiple += p)
                    isPrime[multiple] = false;
            }
        }

        primes = new List<int>();
        for (int i = 2; i <= limit; i++)
            if (isPrime[i])
                primes.Add(i);
    }

    static void Main()
    {
        GeneratePrimes(200000);
        int t = int.Parse(Console.ReadLine());
        StringBuilder sb = new StringBuilder();

        while (t-- > 0)
        {
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                long a = (long)primes[i] * primes[i + 1];
                sb.Append(a);
                if (i < n - 1)
                    sb.Append(' ');
            }
            sb.AppendLine();
        }
        Console.Write(sb.ToString());
    }
}