using System;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        int n = s.Length;

        int[] pi = new int[n];
        for (int i = 1; i < n; i++)
        {
            int j = pi[i - 1];
            while (j > 0 && s[i] != s[j])
                j = pi[j - 1];
            if (s[i] == s[j])
                j++;
            pi[i] = j;
        }

        int candidate = n - pi[n - 1];
        if (n % candidate == 0)
            Console.WriteLine(candidate);
        else
            Console.WriteLine(n);
    }
}