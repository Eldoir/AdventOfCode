using System.Linq;

namespace AdventOfCode;

class Problem_2026_1 : Problem2
{
    public override long GetFirstStar()
    {
        return Lines
            .Select(l => int.Parse(l))
            .GroupBy(l => l)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => acc * g.Key);
    }

    public override long GetSecondStar()
    {
        return 0;
    }

    protected override Test[] TestsFirstStar =>
    [
        new Test("example", 186276)
    ];

    protected override Test[] TestsSecondStar => [];
}
