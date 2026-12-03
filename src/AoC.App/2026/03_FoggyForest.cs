using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_03;

[AoCPuzzle(Year = 2026, Day = 03, Answer1 = "331", Answer2 = "1369", Skip = false)]
public class FoggyForest : PuzzleBase
{
    protected override (string Part1, string Part2) SolvePuzzle(string[] input)
    {
        char[][] forest = [.. input.Select(x => x.ToCharArray())];
        var trees = forest.EnumAll('#').ToHashSet();
        var squares = new HashSet<v2i>();

        Debug.Line($"forest size: {input.Length}x{input[0].Length}");
        Debug.Line($"trees count: {trees.Count}");

        // part1
        var answer1 = trees
            .Sum(x =>
                {
                    var found = 0;

                    // check corners of all possible squares, where x is top left
                    for (var c = 1; c < System.Math.Min(input.Length - x.X, input.Length - x.Y); c++)
                        if (trees.Contains(x + c) && trees.Contains(x + new v2i(c, 0)) && trees.Contains(x + new v2i(0, c)))
                            found++;

                    return found;
                });

        // part2
        var answer2 = answer1 + trees
            .Sum(x =>
            {
                var found = 0;
                // check all possible square sizes (2 is min for smallest diamond rotated square that fits in 3x3)
                for (var s = 2; s <= System.Math.Max(input.Length - x.X, input.Length - x.Y); s++)
                {
                    // check rotated corners
                    for (var sx = 1; sx < s && (x.X + sx < input.Length) && (x.Y + s - sx < input.Length); sx++)
                    {

                        var sy = s - sx;
                        if (forest.TryGet(x + new v2i(sx, sy), out char t) && t == '#' && forest.TryGet(x + new v2i(-sy, sx), out t) && t == '#' && forest.TryGet(x + new v2i(sx - sy, sy + sx), out t) && t == '#')  
                            found++;
                    }
                }

                return found;
            });

        return (answer1.ToString(), answer2.ToString());
    }
}