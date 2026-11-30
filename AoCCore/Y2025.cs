using System;
using System.Collections.Generic;
using System.Text;

namespace AoCCore;

internal class Y2025
{
    /*
L68
L30
R48
L5
R60
L55
L1
L99
R14
L82
    */
    public static void Day01A()
    {
        int current = 50;
        int zeros = 0;

        foreach (var line in Read.StringBatch())
        {
            current += line[1..].Int() * (line[0] == 'L' ? -1 : 1);

            if (current % 100 == 0)
            {
                zeros++;
            }
        }

        Console.WriteLine(current);
        Console.WriteLine(zeros);
    }

    public static void Day01B() // brute force
    {
        int current = 50;
        int zeros = 0;

        foreach (var line in Read.StringBatch())
        {
            int steps = line[1..].Int() * (line[0] == 'L' ? -1 : 1);

            while (steps > 0)
            {
                current++;
                if (current == 100)
                {
                    current = 0;
                }

                if (current == 0)
                    zeros++;

                steps--;
            }

            while (steps < 0)
            {
                current--;
                if (current == -100)
                {
                    current = 0;
                }

                if (current == 0)
                    zeros++;

                steps++;
            }
        }

        Console.WriteLine(current);
        Console.WriteLine(zeros); // 6173 too high, 6166
    }

    // 11-22,95-115,998-1012,1188511880-1188511890,222220-222224,1698522-1698528,446443-446449,38593856-38593862,565653-565659,824824821-824824827,2121212118-2121212124
    public static void Day02A() // brute force
    {
        // 62371645-62509655
        var line = Read.Line().Split(',').Select(x => x.Split('-')).Select(x => (Start: x[0].Long(), End: x[1].Long(), StartStr: x[0], EndStr: x[1])).ToArray();

        long total = 0;

        foreach (var (Start, End, StartStr, EndStr) in line)
        {
            long start = Start;
            if (StartStr.Length % 2 == 1)
            {
                start = (int)Math.Pow(10, StartStr.Length);
            }

            long end = End;
            if (EndStr.Length % 2 == 1)
            {
                end = (int)Math.Pow(10, EndStr.Length - 1);
            }

            while (start <= end)
            {
                string startStr = start.ToString();
                if (startStr[0..(startStr.Length / 2)] == startStr[(startStr.Length / 2)..])
                    total += start;

                start++;
            }
        }

        Console.WriteLine(total); // 31210613313
    }

    public static void Day02B() // brute force
    {
        // 62371645-62509655
        var line = Read.Line().Split(',').Select(x => x.Split('-')).Select(x => (Start: x[0].Long(), End: x[1].Long(), StartStr: x[0], EndStr: x[1])).ToArray();

        Regex r = new("^(\\d+)\\1+$", RegexOptions.Compiled);

        long total = 0;

        foreach (var (Start, End, StartStr, EndStr) in line)
        {
            long start = Start;
            while (start <= End)
            {
                string startStr = start.ToString();
                // if (startStr[0..(startStr.Length / 2)] == startStr[(startStr.Length / 2)..])
                if (r.IsMatch(startStr))
                    total += start;

                start++;
            }
        }

        Console.WriteLine(total); // 41823587546
    }

    public static void Day03A()
    {
        int total = 0;
        foreach (var line in Read.StringBatch())
        {
            char max1 = line[..(line.Length - 1)].Max();
            int index1 = line.IndexOf(max1);

            char max2 = line[(index1 + 1)..].Max();

            total += 10 * (max1 - '0') + max2 - '0';
        }

        Console.WriteLine(total);
    }

    public static void Day03B()
    {
        long total = 0;
        foreach (var line in Read.StringBatch())
        {
            int lastIndex = 0;
            long subtotal = 0;
            for (int i = 0; i < 12; i++)
            {
                string available = line[lastIndex..(line.Length - 11 + i)];
                char max = available.Max();
                lastIndex = available.IndexOf(max) + 1 + lastIndex;

                subtotal += (max - '0') * (long)Math.Pow(10, 11 - i);
            }

            total += subtotal;
        }

        Console.WriteLine(total);
    }

    public static void Current() // Day04A()
    {
        long total = 0;


        Console.WriteLine(total);
    }
}
