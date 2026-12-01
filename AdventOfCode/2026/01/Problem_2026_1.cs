using System;
using System.Linq;

namespace AdventOfCode;

class Problem_2026_1 : Problem2
{
    public override long GetFirstStar()
    {
        return GetResult(mostFrequent: true);
    }

    public override long GetSecondStar()
    {
        return GetResult(mostFrequent: false);
    }

    // Runs in ~0.6ms on puzzle input.
    private long GetFirstStar_V1()
    {
        return Lines
            .Select(l => int.Parse(l))
            .GroupBy(l => l)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => acc * g.Key);
    }

    // Runs in ~0.06ms on puzzle input.
    // Parsing takes > 90% of that time.
    private long GetResult(bool mostFrequent)
    {
        Span<int> counts = stackalloc int[1001];

        for (int i = 0; i < Lines.Length; i++)
            counts[int.Parse(Lines[i])]++;

        int first = mostFrequent ? 0 : int.MaxValue;
        int second = first;
        int third = first;

        int firstId = 0, secondId = 0, thirdId = 0;

        for (int id = 1; id <= 1000; id++)
        {
            int count = counts[id];

            if (count == 0)
                continue;

            if ((count > first) == mostFrequent)
            {
                third = second;
                thirdId = secondId;
                second = first;
                secondId = firstId;
                first = count;
                firstId = id;
            }
            else if ((count > second) == mostFrequent)
            {
                third = second;
                thirdId = secondId;
                second = count;
                secondId = id;
            }
            else if ((count > third) == mostFrequent)
            {
                third = count;
                thirdId = id;
            }
        }

        return (long)firstId * secondId * thirdId;
    }

    protected override Test[] TestsFirstStar =>
    [
        new Test("example", 186276)
    ];

    protected override Test[] TestsSecondStar =>
    [
        new Test("example", 193050)
    ];
}
