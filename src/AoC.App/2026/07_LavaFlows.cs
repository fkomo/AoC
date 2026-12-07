using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_07;

[AoCPuzzle(Year = 2026, Day = 07, Answer1 = "12663,19080", Answer2 = null, Skip = false)]
public class LavaFlows : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var map = input
			.Select(x => x.Split(' '))
			.DistinctBy(x => x[0])
			.ToDictionary(x => x[0], 
				x =>
				{
					if (x[2] == "between")
						return (args: new string[] { x[3], x[5] }, offset: v2i.Zero);

					else if (x[2] == "at")
						return (args: [], offset: new v2i(x[3].ToNumArray()));

					return (args: [x[4]], offset: new v2i(x[2].ToNumArray()));
				}
			);

		// part1
		var shovelAt = GetLocation("SHOVEL", map);
		var answer1 = $"{shovelAt.X},{shovelAt.Y}";

		// part2
		string answer2 = null;

		return (answer1?.ToString(), answer2?.ToString());
	}

	static v2i GetLocation(string key, Dictionary<string, (string[] args, v2i offset)> map)
	{
		var (args, offset) = map[key];

		if (args.Length == 0)
			return offset;

        if (args.Length == 2)
			return (GetLocation(args[0], map) + GetLocation(args[1], map)) / 2;

		return offset + GetLocation(args[0], map);
	}
}