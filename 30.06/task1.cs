using System;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        string t = Console.ReadLine();
        int n = s.Length;
        if (s == t)
        {
            Console.WriteLine(0);
            return;
        }
        string doubled = s + s;
        int m = t.Length;
        int[] pi = new int[m];
        for (int i = 1; i < m; i++)
        {
            int j = pi[i - 1];
            while (j > 0 && t[i] != t[j])
                j = pi[j - 1];
            if (t[i] == t[j])
                j++;
            pi[i] = j;
        }
        int bestStart = -1;
        int jj = 0;

        for (int i = 0; i < doubled.Length; i++)
        {
            while (jj > 0 && doubled[i] != t[jj])
                jj = pi[jj - 1];

            if (doubled[i] == t[jj])
                jj++;

            if (jj == m)
            {
                int start = i - m + 1;
                if (start >= 1 && start < n)
                {
                    if (start > bestStart)
                        bestStart = start;
                }
                jj = pi[jj - 1];
            }
        }
        if (bestStart == -1)
            Console.WriteLine(-1);
        else
            Console.WriteLine(n - bestStart);
    }
}