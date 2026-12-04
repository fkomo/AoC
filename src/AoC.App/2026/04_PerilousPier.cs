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

        // 19ms

        return (answer1.ToString(), answer2.ToString());
    }

    static int FewestNumOfInstructions(string barcode)
    {
        var distinctColors = barcode.Distinct().Count(x => x != '?');
        if (distinctColors <= 1)
            return 1;

        for (var length = distinctColors; length < barcode.Length; length++)
            if (CheckPatternLength(barcode, length))
                return length;

        return barcode.Length;
    }

    static bool CheckPatternLength(string barcode, int length)
    {
        for (var p = 0; p < length; p++)
        {
            var pLast = '.';
            for (var i = 0; i < barcode.Length && p + i < barcode.Length; i += length)
            {
                if (pLast == '.' && barcode[p + i] != '?')
                    pLast = barcode[p + i];

                else if (pLast != '.' && barcode[p + i] != '?' && pLast != barcode[p + i])
                    return false;
            }
        }

        return true;
    }
}