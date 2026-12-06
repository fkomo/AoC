using Ujeby.AoC.Common;

namespace Ujeby.AoC.App._2026_06;

[AoCPuzzle(Year = 2026, Day = 06, Answer1 = "603", Answer2 = null, Skip = false)]
public class ObscuredAirfield : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var numInput = input
			.Select(x => x.Split(',', '-')
			.Select(long.Parse)
			.ToArray())
			.ToArray();

		var grid = numInput
            .SelectMany(x => x)
			.Distinct()
			.ToDictionary(
				x => x, 
				x => numInput
						.Where(xx => xx.AsSpan()[1..].Contains(x))
						.Select(xx => xx[0])
							.Concat(numInput.Where(xx => xx[0] == x).SelectMany(x => x[1..]))
						.Distinct()
						.ToArray()
				);

		var gridSize = System.Math.Sqrt(grid.Count);
        Debug.Line($"grid size: {gridSize}x{gridSize} ({grid.Count} ids)");

		var corners = grid.Where(x => x.Value.Length == 2).Select(x => x.Key).ToArray();
        Debug.Line($"corners: {string.Join(", ", corners)}");

		// part1
		var corner1 = corners[0];
		var distCorner1 = GetDistanceFrom(corner1, grid);

		var oppositeCornerId = distCorner1.OrderByDescending(x => x.Value).First().Key;
		var neighbourCorner2Id = corners.First(x => x != oppositeCornerId && x != corner1);

        var distCorner2 = GetDistanceFrom(neighbourCorner2Id, grid)
            .Where(x => x.Value == gridSize - 1)
            .Select(x => x.Key)
            .ToArray();

        var answer1 = distCorner1
			.Where(x => x.Value == gridSize - 1)
			.Select(x => x.Key)
			.Intersect(distCorner2)
			.Single();

		// part2
		string answer2 = null;

		return (answer1.ToString(), answer2?.ToString());
	}

    static Dictionary<long, int> GetDistanceFrom(long startId, Dictionary<long, long[]> grid)
    {
        var dist = grid.Keys.ToDictionary(x => x, x => 0);
        var visited = grid.Keys.ToDictionary(x => x, x => false);

		var idQueue = new Queue<(long Id, int Distance)>();
		idQueue.Enqueue((startId, 0));

		while (idQueue.Count > 0)
		{
            var (id, distance) = idQueue.Dequeue();
            
			dist[id] = distance;
            
			foreach (var nextId in grid[id].Where(x => !visited[x]))
			{
                visited[nextId] = true;

                idQueue.Enqueue((nextId, distance + 1));
			}
        }

		return dist;
    }
}