using Ujeby.AoC.Common;

namespace Ujeby.AoC.App._2026_04;

[AoCPuzzle(Year = 2026, Day = 04, Answer1 = "7928", Answer2 = "1844", Skip = false)]
public class PerilousPier : PuzzleBase
{
    protected override (string Part1, string Part2) SolvePuzzle(string[] input)
    {
        // part1
        var answer1 = input.Sum(FewestNumOfInstructions);

        // part2
        var answer2 = FewestNumOfInstructions(string.Join(string.Empty, input));

        return (answer1.ToString(), answer2.ToString());
    }

    static int FewestNumOfInstructions(string barcode)
    {
        var distinctColors = barcode.Distinct().Count(x => x != '?');
        if (distinctColors <= 1)
            return 1;

        var pattern = new char[barcode.Length];

        for (var len = distinctColors; len < barcode.Length; len++)
        {
            var patternFound = true;

            // clear pattern
            for (var i = 0; i < pattern.Length; i++)
                pattern[i] = '.';

            for (var i = 0; i < barcode.Length; i++)
            {
                var pId = i % len;

                if (pattern[pId] == '.' && barcode[i] != '?')
                    pattern[pId] = barcode[i];

                else if (pattern[pId] != '.' && barcode[i] != '?' && pattern[pId] != barcode[i])
                {
                    patternFound = false;
                    break;
                }
            }

            if (patternFound)
                return len;
        }

        return barcode.Length;
    }
}