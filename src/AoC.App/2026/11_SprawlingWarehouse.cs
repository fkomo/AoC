using Ujeby.AoC.Common;
using Ujeby.Extensions;

namespace Ujeby.AoC.App._2026_11;

[AoCPuzzle(Year = 2026, Day = 11, Answer1 = "314247458", Answer2 = null, Skip = false)]
public class SprawlingWarehouse : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
    {
        var program = input
            .Select(x => (nums: x.ToNumArray(), accSign: x.Contains("acc +") ? 1 : -1, gt: x.Contains('>')))
            .ToArray();

        // part1
        var answer1 = RunProgram(program, 2026L);

        // part2
        var answer2 = 0L;

        return (answer1.ToString(), answer2.ToString());
    }

    static long RunProgram((long[] nums, int accSign, bool gt)[] program, long acc)
    {
        foreach (var (nums, accSign, gt) in program)
        {
            if (nums.Length == 2 && ((gt && acc <= nums[1]) || (!gt && acc >= nums[1])))
                continue;

            acc = accSign * acc + nums[0];
        }

        return acc;
    }
}