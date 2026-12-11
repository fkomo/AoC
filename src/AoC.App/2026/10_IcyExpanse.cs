using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_10;

[AoCPuzzle(Year = 2026, Day = 10, Answer1 = "34749388800", Answer2 = null, Skip = false)]
public class IcyExpanse : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var maps = input
			.Split(string.Empty)
			.Select(x => x.ToCharMap())
			.ToArray();

		// part1
		var answer1 = maps
			.Select(x => MinInstructions(x.Copy()))
			.Aggregate((a, b) => a * b);

		// part2
		//var answer2 = MinInstructionsBroadcastMode(maps[0].Copy()); // 26 in 1s
        var answer2 = MinInstructionsBroadcastMode(maps[1].Copy()); // 
        //var answer2 = MinInstructionsBroadcastMode(maps[2].Copy()); // 30 in 19s
        //var answer2 = MinInstructionsBroadcastMode(maps[3].Copy()); // 60 in 3s
        //var answer2 = MinInstructionsBroadcastMode(maps[4].Copy()); // 507 in 2s

        //var answer2 = maps
        //    .Select(MinInstructionsBroadcastMode)
        //    .Aggregate((a, b) => a * b);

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
        var shelters = map.EnumAll('S').OrderBy(x => x.X).ToArray();
        foreach (var x in shelters)
            map.Set(x, '.');

        var robots = map.EnumAll('@').OrderBy(x => x.X).ToArray();
        foreach (var x in robots)
            map.Set(x, '.');

        var queue = new Queue<(v2i[] prev, v2i[] current, long steps)>();
		queue.Enqueue((robots, robots, 0));

		var cache = new Dictionary<string, long>();

		var minSteps = long.MaxValue;
		while (queue.Count > 0)
		{
			var (prev, current, steps) = queue.Dequeue();

			if (steps >= minSteps)
				continue;

			var cacheKey = string.Join(':', current.Select(x => x.ToString()));
			if (cache.TryGetValue(cacheKey, out long cachedSteps) && cachedSteps < steps)
				continue;

			//DebugPrint(map, current, shelters);
			Debug.LineTs($"queue#{queue.Count}: steps={steps} | minsteps={minSteps} | cached={cache.Count}", ifElapsed: 10);
			//Debug.Line();

			steps++;
			foreach (var step in v2i.UpRightDownLeft)
			{
				var next = current.Select(x => map.Get(x + step) == '#' ? x : x + step).ToArray();

                // no movement or step back
                if (next.SequenceEqual(current) || next.SequenceEqual(prev))
                    continue;

				// all in shelter
				if (next.SequenceEqual(shelters))
				{
                    minSteps = System.Math.Min(minSteps, steps);
                    Debug.Line($"map {map.ToAAB2i().Size}: shelter found after {minSteps} steps");
					break;
				}

				var nextCacheKey = string.Join(':', next.Select(x => x.ToString()));
                if (!cache.TryAdd(nextCacheKey, steps))
				{
					if (cache[nextCacheKey] <= steps)
                        continue;

					cache[nextCacheKey] = steps;
                }
                
				queue.Enqueue((current, next, steps));
            }
        }

		Debug.Line($"map {map.ToAAB2i().Size}: min {minSteps} steps");

		return minSteps;
	}

	static void DebugPrint(char[][] map, v2i[] robots, v2i[] shelters)
	{
		var copy = map.Copy();

		foreach (var x in robots)
			copy.Set(x, '@');

        foreach (var x in shelters)
            copy.Set(x, 'S');

        foreach (var row in copy)
			Debug.Line(new string(row));
	}
}