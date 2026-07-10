using System;
using System.Collections.Generic;

class Program
{
    
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());
        for (int i = 0; i < t; i++)
        {
            string[] abc = Console.ReadLine().Split();
            int a = int.Parse(abc[0]);
            int b = int.Parse(abc[1]);
            int c = int.Parse(abc[2]);

            for (int j = 0; j < 5; j++)
            {
                if (a <= b && a <= c)
                    a++;
                else if (b <= a && b <= c)
                    b++;
                else
                    c++;
            }
            Console.WriteLine(a * b * c);
        }
    }
}