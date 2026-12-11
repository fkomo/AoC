using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_10;

[AoCPuzzle(Year = 2026, Day = 10, Answer1 = "34749388800", Answer2 = null, Skip = false)]
public class IcyExpanse : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var maps = input.Split(string.Empty).Select(x => x.ToCharMap());

		// part1
		var answer1 = maps
			.Select(MinInstructions)
			.Aggregate((a, b) => a * b);

		// part2
		var answer2 = maps
            .Select(MinInstructionsBroadcastMode)
            .Aggregate((a, b) => a * b);

        return (answer1.ToString(), answer2.ToString());
	}

	static long MinInstructions(char[][] map)
	{
        var robots = map.EnumAll('@').OrderBy(x => x.X).ToArray();
        
		var shelters = map.EnumAll('S').OrderBy(x => x.X).ToArray();
		foreach (var s in shelters)
            map.Set(s, '.');

        return robots
			.Zip(shelters)
			.Sum(x => map.FloodFillNonRecWithDistance(x.First, v2i.UpDownLeftRight, '#')[x.Second]);
	}

	static long MinInstructionsBroadcastMode(char[][] map)
	{

		return 0;
	}

	static void DebugPrint(char[][] map)
	{
		foreach (var row in map)
			Debug.Line(new string(row));
	}
}