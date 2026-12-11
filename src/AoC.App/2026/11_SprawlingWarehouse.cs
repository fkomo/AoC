using Ujeby.AoC.Common;
using Ujeby.Extensions;

namespace Ujeby.AoC.App._2026_11;

[AoCPuzzle(Year = 2026, Day = 11, Answer1 = "314247458", Answer2 = null, Skip = false)]
public class SprawlingWarehouse : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var program = input
			.Select(x => (nums: x.ToNumArray(), add: x.Contains("acc +"), gt: x.Contains('>')))
			.ToArray();

		// part1
		var acc = 2026L;
		foreach (var (nums, add, gt) in program)
		{
			if (nums.Length == 2 && ((gt && acc <= nums[1]) || (!gt && acc >= nums[1])))
				continue;

			acc = add ? acc + nums[0] : nums[0] - acc; 
		}

		var answer1 = acc;

		// part2
		var answer2 = 0L;

		return (answer1.ToString(), answer2.ToString());
	}
}