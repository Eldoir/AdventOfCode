using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode;

class Problem_2026_2 : Problem2
{
    private static readonly char[] Colors = ['r', 'o', 'y', 'g', 'b', 'v'];

    // Precomputed table for the first star.
    // Contains the distance from each color to each other color.
    // Ex: Map['r']['g'] = 3, because it takes 3 steps to go from red to green.
    private static readonly Dictionary<char, Dictionary<char, int>> Map =
        Colors.ToDictionary(
            from => from,
            from => Colors
                .Select((to, index) => new
                {
                    Color = to,
                    Distance = (index - Array.IndexOf(Colors, from) + 5) % 6 + 1
                })
                .ToDictionary(x => x.Color, x => x.Distance)
        );

    public override long GetFirstStar()
    {
        string line = Lines[0];
        long sum = 0;
        char current = 'r';
        for (int i = 0; i < line.Length; i++)
        {
            char to = line[i];
            sum += Map[current][to];
            current = to;
        }

        return sum;
    }

    public override long GetSecondStar()
    {
        return 0;
    }

    protected override Test[] TestsFirstStar =>
    [
        new Test("example", 16),
        new Test("test_first_star_1", 11),
        new Test("test_first_star_2", 30),
        new Test("test_first_star_3", 35),
    ];

    protected override Test[] TestsSecondStar =>
    [
        new Test("example", 0)
    ];
}
