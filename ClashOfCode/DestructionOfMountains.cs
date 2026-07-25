// Add Clash of Code mountain solution

using System;
using System.Collections.Generic;

class Player
{
    static void Main(string[] args)
    {
        /*
        while (true)
        {
            List<int> m = new List<int>();

            for (int i = 0; i < 8; i++)
            {
                int mountainH = int.Parse(Console.ReadLine());
                m.Add(mountainH);
            }

            List<int> copym = new List<int>(m);
            int pom = 0;

            for (int i = 0; i < 7; i++)
            {
                for (int j = i + 1; j < 8; j++)
                {
                    if (m[i] > m[j])
                    {
                        pom = m[i];
                        m[i] = m[j];
                        m[j] = pom;
                    }
                }
            }

            int max = m[7];
            int index = 0;

            for (int i = 0; i < 8; i++)
            {
                if (copym[i] == max)
                {
                    index = i;
                }
            }

            Console.WriteLine(index);
        }
        */

        while (true)
        {
            int maxHeight = 0;
            int maxIndex = 0;

            for (int i = 0; i < 8; i++)
            {
                int mountainH = int.Parse(Console.ReadLine());

                if (mountainH > maxHeight)
                {
                    maxHeight = mountainH;
                    maxIndex = i;
                }
            }

            Console.WriteLine(maxIndex);
        }
    }
}
