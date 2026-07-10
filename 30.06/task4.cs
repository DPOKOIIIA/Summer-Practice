using System;
using System.Collections.Generic;

class Program
{
    class State
    {
        public int Length;
        public int Link;
        public Dictionary<char, int> Next;

        public State()
        {
            Next = new Dictionary<char, int>();
        }
    }

    static void Main()
    {
        string s = Console.ReadLine();
        int n = s.Length;
        var st = new List<State>();
        st.Add(new State { Length = 0, Link = -1 });
        int last = 0;

        foreach (char c in s)
        {
            int cur = st.Count;
            st.Add(new State { Length = st[last].Length + 1 });

            int p = last;
            while (p != -1 && !st[p].Next.ContainsKey(c))
            {
                st[p].Next[c] = cur;
                p = st[p].Link;
            }

            if (p == -1)
            {
                st[cur].Link = 0;
            }
            else
            {
                int q = st[p].Next[c];
                if (st[p].Length + 1 == st[q].Length)
                {
                    st[cur].Link = q;
                }
                else
                {
                    int clone = st.Count;
                    st.Add(new State
                    {
                        Length = st[p].Length + 1,
                        Next = new Dictionary<char, int>(st[q].Next),
                        Link = st[q].Link
                    });
                    while (p != -1 && st[p].Next.ContainsKey(c) && st[p].Next[c] == q)
                    {
                        st[p].Next[c] = clone;
                        p = st[p].Link;
                    }
                    st[q].Link = clone;
                    st[cur].Link = clone;
                }
            }
            last = cur;
        }
        long distinct = 0;
        for (int i = 1; i < st.Count; i++)
        {
            distinct += st[i].Length - st[st[i].Link].Length;
        }

        Console.WriteLine(distinct);
    }
}