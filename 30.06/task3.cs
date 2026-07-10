using System;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        int n = s.Length;
        char[] revArr = s.ToCharArray();
        Array.Reverse(revArr);
        string rev_s = new string(revArr);
        string t = s + '#' + rev_s;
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
        Console.WriteLine(pi[m - 1]);
    }
}