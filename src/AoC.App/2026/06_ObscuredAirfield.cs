using Ujeby.AoC.Common;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_06;

[AoCPuzzle(Year = 2026, Day = 06, Answer1 = "603", Answer2 = "27,45", Skip = false)]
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

        var gridSize = (int)System.Math.Sqrt(grid.Count);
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
        var gridCoordinates = GetGridCoordinates(grid, corner, 1, 2, 3, 2026);
        var knownGlobalCoordinates = new Dictionary<int, v2i>
        {
            { 1, new v2i(47, 30) },
            { 2, new v2i(29, 59) },
            { 3, new v2i(56, 35) },
        };

        var light2026 = FindCoordsOf(2026, gridCoordinates, knownGlobalCoordinates);
        var answer2 = $"{light2026.X},{light2026.Y}";

        return (answer1.ToString(), answer2.ToString());
    }

    static v2i FindCoordsOf(int desired, Dictionary<int, v2i> gridCoordinates, Dictionary<int, v2i> knownGlobalCoordinates)
    {
        var localCenterLight = 1;
        var localCenterLightCoordinate = gridCoordinates[localCenterLight];
        var local = gridCoordinates
            .ToDictionary(
                x => x.Key,
                x => x.Value - localCenterLightCoordinate);

        bool ValidateAgainstGlobal(Dictionary<int, v2i> dict) =>
            dict
                .Where(x => x.Key != desired)
                .All(x => x.Value + knownGlobalCoordinates[localCenterLight] == knownGlobalCoordinates[x.Key]);

        // all 90deg rotations and x/y flips
        for (var i = 0; i < 4; i++)
        {
            local = local.ToDictionary(x => x.Key, x => x.Value.RotateCCW());
            if (ValidateAgainstGlobal(local))
                return local[desired] + knownGlobalCoordinates[localCenterLight];

            var flipX = local.ToDictionary(x => x.Key, x => new v2i(-x.Value.X, x.Value.Y));
            if (ValidateAgainstGlobal(flipX))
                return flipX[desired] + knownGlobalCoordinates[localCenterLight];

            var flipY = local.ToDictionary(x => x.Key, x => new v2i(x.Value.X, -x.Value.Y));
            if (ValidateAgainstGlobal(flipY))
                return flipY[desired] + knownGlobalCoordinates[localCenterLight];
        }

        // should not come to this!

        return v2i.Zero;
    }

    static Dictionary<int, v2i> GetGridCoordinates(Dictionary<int, int[]> grid, int corner, params int[] watched)
    {
        var visited = new HashSet<int>();
        var coordinates = new Dictionary<int, v2i>();

        void Visit(int id, int x, int y)
        {
            visited.Add(id);
            if (watched.Contains(id))
                coordinates.Add(id, new v2i(x, y));
        }

        var gridSize = (int)System.Math.Sqrt(grid.Count);

        // first row
        var rowStart = corner;
        var current = rowStart;
        Visit(current, 0, 0);

        for (int x = 1, y = 0; x < gridSize; x++)
        {
            current = grid[current].First(x => !visited.Contains(x) && (grid[x].Length == 3 || grid[x].Length == 2));
            Visit(current, x, y);
        }

        for (var y = 1; y < gridSize - 1; y++)
        {
            // first in row
            current = grid[rowStart].First(x => !visited.Contains(x) && grid[x].Length == 3);
            Visit(current, 0, y);

            rowStart = current;
            // step over all inner
            for (var x = 1; x < gridSize - 1; x++)
            {
                current = grid[current].First(x => !visited.Contains(x) && grid[x].Length == 4 && grid[x].Count(xx => visited.Contains(xx)) == 2);
                Visit(current, x, y);
            }

            // last in row (edge)
            Visit(grid[current].First(x => !visited.Contains(x) && grid[x].Length == 3 && grid[x].Count(xx => visited.Contains(xx)) == 2), gridSize - 1, y);
        }

        // last row
        current = grid[rowStart].First(x => !visited.Contains(x));
        Visit(current, 0, gridSize - 1);

        for (int x = 1, y = gridSize - 1; x < gridSize; x++)
        {
            current = grid[current].First(x => !visited.Contains(x) && (grid[x].Length == 3 || grid[x].Length == 2));
            Visit(current, x, y);
        }

        return coordinates;
    }

    static int[] GetDiagonalIds(int cornerId, Dictionary<int, int[]> grid, out HashSet<int> visited)
    {
        var diagonalIds = new List<int>();
        var diagonalDistance = (int)System.Math.Sqrt(grid.Count) - 1;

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