using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_07;

[AoCPuzzle(Year = 2026, Day = 07, Answer1 = "12663,19080", Answer2 = null, Skip = false)]
public class LavaFlows : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
        var mapUsed = new Dictionary<string, (string[] args, v2i offset)>();

        // part1
        var shovelAt = GetLocation("SHOVEL", input, mapUsed);
		var answer1 = $"{shovelAt.X},{shovelAt.Y}";

        // part2
        Debug.Line($"{mapUsed.Count}/{input.Length} lines used");

        //var unused = input
        //    .Select(x => x.Split())
        //    .Where(x => !mapUsed.ContainsKey(x[0]))
        //    .GroupBy(x => x[0])
        //    .ToDictionary(x => x.Key, x => x.ToArray());

        string answer2 = null;

		return (answer1?.ToString(), answer2?.ToString());
	}

	static (string[] args, v2i offset) Parse(string line)
	{
		var parts = line.Split(' ');

        if (parts[2] == "between")
            return (args: [parts[3], parts[5]], offset: v2i.Zero);

        else if (parts[2] == "at")
            return (args: [], offset: new v2i(parts[3].ToNumArray()));

        return (args: [parts[4]], offset: new v2i(parts[2].ToNumArray()));
    }

	static v2i GetLocation(string key, string[] input, Dictionary<string, (string[] args, v2i offset)> map)
	{
        var lines = input.Where(x => x.StartsWith(key + " ")).ToArray();
        if (lines.Length == 0)
        {
            Debug.Line($"{key} not found");
            return v2i.Zero;
        }
        else if (lines.Length > 1)
        {
            Debug.Line($"multiple {key}'s found:");

            foreach (var line in lines)
                Debug.Line($"  L[ line");

            return v2i.Zero;
        }

        var (args, offset) = Parse(lines[0]);

		if (!map.ContainsKey(key))
			map.Add(key, (args, offset));

        if (args.Length == 0)
			return offset;

        if (args.Length == 2)
			return (GetLocation(args[0], input, map) + GetLocation(args[1], input, map)) / 2;

		return offset + GetLocation(args[0], input, map);
	}
}