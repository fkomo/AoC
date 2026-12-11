using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_10;

[AoCPuzzle(Year = 2026, Day = 10, Answer1 = "34749388800", Answer2 = null, Skip = false)]
public class IcyExpanse : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var regions = input.Split(string.Empty).Select(x => x.ToCharMap());

		// part1
		var answer1 = regions
			.Select(MinimumInstructions)
			.Aggregate((a, b) => a * b);

		// part2
		string answer2 = null;

		return (answer1.ToString(), answer2?.ToString());
	}

	static long MinimumInstructions(char[][] map)
	{
        var mapSize = map.ToAAB2i().Size;
        var robots = map.EnumAll('@').OrderBy(x => x.X).ToArray();
        var shelters = map.EnumAll('S').OrderBy(x => x.X).ToArray();

        // split into separate maps (each robot its own)
        var subMaps = new List<char[][]>();
		for (var i = 0; i < robots.Length; i++)
            subMaps.Add(map.TakeSub(new aab2i(robots[i] - 1, shelters[i] + 1)));

		return subMaps.Sum(sm =>
		{
			// each submap has robot and shelter at the exact position
			var robot = new v2i(1);
			var shelter = sm.ToAAB2i().Max - 1;

			sm.Set(shelter, '.');
			var filled = sm.FloodFillNonRecWithDistance(robot, v2i.UpDownLeftRight, '#');

			return filled[shelter];
		});
	}

	static void DebugPrint(char[][] map)
	{
		foreach (var row in map)
			Debug.Line(new string(row));
	}
}