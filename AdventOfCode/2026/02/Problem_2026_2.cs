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

    // Precomputed table for the second star.
    // For a input of vrvbvg:
    // - We know that the letters rgbv are present
    // - Which makes a bitmask of 100111 (r = 1, o = 0, y = 0, g = 1, b = 1, v = 1)
    // - Which is equal to 39
    // - We know that the optimal arrangement of vrvbvg is rvvvbg, because it maximizes the distance between each letter (starting from r).
    // - Then we check DeltaMap at index 39, which gives us the sum of the distances between each letter in the optimal arrangement.
    // - DeltaMap[39] = 3, because the distance between r and v is 1, between v and b is 1, and between b and g is 1, for a total of 3.
    // - Result: 6 * length - DeltaMap[39] = 6 * 6 - 3 = 33
    // - Because it's equivalent to: rvvvbg => 6 + 5 + 6 + 6 + 5 + 5 = 33
    private static ReadOnlySpan<byte> DeltaMap =>
    [
        0, 1, 2, 2, 3, 3, 3, 3,
        2, 4, 4, 4, 3, 4, 4, 4,
        1, 3, 4, 4, 3, 5, 4, 5,
        2, 4, 4, 5, 3, 5, 4, 5,
        0, 1, 2, 2, 3, 3, 3, 3,
        2, 4, 4, 4, 3, 4, 4, 4,
        1, 3, 4, 4, 3, 5, 4, 5,
        2, 4, 4, 5, 3, 5, 4, 5
    ];

    public override long GetSecondStar()
    {
        string line = Lines[0];
        byte n = 0;
        for (int i = 0; i < line.Length && n < 63; i++)
        {
            n |= line[i] switch
            {
                'r' => 32,
                'o' => 16,
                'y' => 8,
                'g' => 4,
                'b' => 2,
                'v' => 1,
                _ => 0
            };
        }
        return 6 * line.Length - DeltaMap[n];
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
        new Test("test_second_star_1", 32),
        new Test("test_second_star_2", 33),
        new Test("test_second_star_3", 55),
        new Test("test_second_star_4", 103)
    ];
}
