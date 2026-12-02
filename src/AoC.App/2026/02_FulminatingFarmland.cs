using Ujeby.AoC.Common;

namespace Ujeby.AoC.App._2026_02;

[AoCPuzzle(Year = 2026, Day = 02, Answer1 = "3681", Answer2 = "5935", Skip = false)]
public class FulminatingFarmland : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var program = input.Single();
        var waypoints = "roygbv";

        // part1
        var answer1 = 0;

		var currentPos = waypoints.IndexOf('r');
		foreach (var p in program)
		{
			answer1 += GetDistanceTo(p, waypoints, currentPos, out int nextPos);
			currentPos = nextPos;
		}

		// part2
		var answer2 = 0;
		var wpCount = program.Distinct().ToDictionary(x => x, x => program.Count(x));

        currentPos = waypoints.IndexOf('r');
        foreach (var p in program)
        {
            var farthest = wpCount
                .Where(x => x.Value > 0)
                .ToDictionary(x => x.Key, x =>
                {
                    var d = GetDistanceTo(x.Key, waypoints, currentPos, out int pos);
                    return (Position: pos, Distance: d);
                })
				.OrderByDescending(x => x.Value.Distance)
				.First();

			wpCount[farthest.Key]--;

            answer2 += farthest.Value.Distance;
            currentPos = farthest.Value.Position;
        }

        return (answer1.ToString(), answer2.ToString());
	}

    static int GetDistanceTo(char waypoint, string waypoints, int currentPos, out int nextPos)
    {
        nextPos = waypoints.IndexOf(waypoint);

        if (nextPos > currentPos)
            return nextPos - currentPos;
        
		else if (nextPos < currentPos)
            return waypoints.Length - currentPos + nextPos;

		return waypoints.Length;
    }
}