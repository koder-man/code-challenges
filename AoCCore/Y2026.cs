namespace AoCCore;

internal class Y2026
{
    /*
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
    */
    public static void Day01A()
    {
        var product = Read.LongBatch().GroupBy(x => x)
            .Select(x => (C: x.Count(), V: x.Key))
            .OrderByDescending(x => x.C)
            .Take(3)
            .Select(x => x.V)
            .Aggregate(1L, (a, b) => a * b);

        Console.WriteLine(product);
    }

    public static void Day01B()
    {
        var product = Read.LongBatch().GroupBy(x => x)
            .Select(x => (C: x.Count(), V: x.Key))
            .OrderBy(x => x.C)
            .Take(3)
            .Select(x => x.V)
            .Aggregate(1L, (a, b) => a * b);

        Console.WriteLine(product);
    }

    public static void Day02A()
    {
        var input = Read.Line();
        int total = 0;

        string indexes = "roygbv";

        var current = 0;
        foreach (var c in input)
        {
            var next = indexes.IndexOf(c) - current;
            if (next <= 0)
                next += 6;

            current = indexes.IndexOf(c);
            total += next;
        }

        Console.WriteLine(total);
    }

    public static void Day02B()
    {
        var input = Read.Line();
        int total = 0;

        string indexes = "roygbv";

        string newInput = new string(input.OrderByDescending("oygbvr".IndexOf).ToArray());

        var current = 0;
        foreach (var c in newInput)
        {
            var next = indexes.IndexOf(c) - current;
            if (next <= 0)
                next += 6;

            current = indexes.IndexOf(c);
            total += next;
        }

        Console.WriteLine(total);
    }

    public static void Current() // Day03A()
    {
        var input = Read.Line();
        int total = 0;


        Console.WriteLine(total);
    }
}
