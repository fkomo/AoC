using Ujeby.AoC.Common;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_06;

[AoCPuzzle(Year = 2026, Day = 06, Answer1 = "603", Answer2 = null, Skip = false)]
public class ObscuredAirfield : PuzzleBase
{
    protected override (string Part1, string Part2) SolvePuzzle(string[] input)
    {
        var numInput = input
            .Select(x => x
                .Split(',', '-')
                .Select(int.Parse)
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
        var corner = corners[0]; // one of the grid corners
        var diagonals = GetDiagonalIds(corner, grid, out HashSet<int> visited); // all ids on diagonal opposite to corner
        var currentId = diagonals.First(x => grid[x].Length == 2); // one of the diagonal ends (grid corners), nextId = -1;
        var prevId = -1L;

        // move diagonally from corner to center
        for (var i = 0; i < diagonals.Length / 2; i++)
        {
            var halfStepId = grid[currentId].Single(x => x != prevId && visited.Contains(x));
            var stepId = grid[halfStepId].Single(x => x != currentId && diagonals.Contains(x));

            prevId = halfStepId;
            currentId = stepId;
        }

        var answer1 = currentId;

        // part2

        //var light1At = new v2i(47, 30);
        //var light2At = new v2i(29, 59);
        //var light3At = new v2i(56, 35);
        // sample
        //var light1At = new v2i(11, 20);
        //var light2At = new v2i(10, 22);
        //var light3At = new v2i(12, 20);

        string answer2 = null;

        return (answer1.ToString(), answer2?.ToString());
    }

    static int[] GetDiagonalIds(int cornerId, Dictionary<int, int[]> grid, out HashSet<int> visited)
    {
        var diagonalIds = new List<int>();
        var diagonalDistance = System.Math.Sqrt(grid.Count) - 1;

        visited = [cornerId];

        var idQueue = new Queue<(int Id, int Distance)>();
        idQueue.Enqueue((cornerId, 0));

        while (idQueue.Count > 0)
        {
            var (id, distance) = idQueue.Dequeue();
            foreach (var nextId in grid[id])
            {
                if (visited.Contains(nextId))
                    continue;

                visited.Add(nextId);

                if (distance + 1 == diagonalDistance)
                    diagonalIds.Add(nextId);

                else
                    idQueue.Enqueue((nextId, distance + 1));
            }
        }

        return [.. diagonalIds];
    }
}