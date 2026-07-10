using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());
        List<int> answers = new List<int>();
        for (int i = 0; i < t; i++)
        {
            int x = int.Parse(Console.ReadLine());
            answers.Add(x);
        }
        foreach (int ans in answers)
        {
            Console.WriteLine(ans);
        }
    }
}