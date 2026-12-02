using Ujeby.AoC.Common;

namespace Ujeby.AoC.App._2026_01;

[AoCPuzzle(Year = 2026, Day = 01, Answer1 = "11420235", Answer2 = "54025476", Skip = false)]
public class DustyShed : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var ids = input.Select(x => long.Parse(x)).ToArray();

		var mostCommonIds = ids
			.Distinct()
			.ToDictionary(x => x, x => ids.Count(y => y == x))
			.OrderByDescending(x => x.Value)
			.Select(x => x.Key)
			.ToArray();

        // part1
        var answer1 = mostCommonIds
			.Take(3)
			.Aggregate((x, y) => x * y);

        // part2
        var answer2 = mostCommonIds
            .TakeLast(3)
            .Aggregate((x, y) => x * y);

        return (answer1.ToString(), answer2.ToString());
	}
}