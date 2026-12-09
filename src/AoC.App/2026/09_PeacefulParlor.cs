using System.Data;
using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_09;

[AoCPuzzle(Year = 2026, Day = 09, Answer1 = "8071106047", Answer2 = null, Skip = false)]
public class PeacefulParlor : PuzzleBase
{
    protected override (string Part1, string Part2) SolvePuzzle(string[] input)
    {
        var mainboard = input.Select(x => x.ToCharArray()).ToArray();

        // traces vs connected neighbours
        var traces = new Dictionary<char, v2i[]>
        {
            { '|', [v2i.Up, v2i.Down] },
            { '-', [v2i.Left, v2i.Right] },
            { 'F', [v2i.Right, v2i.Up] },
            { '7', [v2i.Left, v2i.Up] },
            { 'L', [v2i.Right, v2i.Down] },
            { 'J', [v2i.Left, v2i.Down] },
        };

        PrintMainboard(mainboard);

        // part1
        var damaged = mainboard.EnumAll('.').ToList();

        void Repair(int damagedIdx, char trace)
        {
            mainboard.Set(damaged[damagedIdx], trace);
            damaged.RemoveAt(damagedIdx);
        }

        while (damaged.Count > 0)
        {
            var damageBefore = damaged.Count;

            for (var i = 0; i < damaged.Count; i++)
            {
                var repairTrace = traces.Where(rt => rt.Value.All(n => mainboard.TryGet(damaged[i] + n, out char neigbourTrace) && neigbourTrace != '#' && (neigbourTrace == '.' || traces[neigbourTrace].Any(nt => nt.Inv() == n))))
                    .Select(x => x.Key)
                    .ToArray();

                // exact match
                if (repairTrace.Length == 1)
                { 
                    Repair(i, repairTrace[0]);
                    break;
                }
                
                // multiple matches, but only one perfect
                if (repairTrace.Length > 1)
                {
                    var perfectMatch = repairTrace.SingleOrDefault(rt => traces[rt].All(n => mainboard.TryGet(damaged[i] + n, out char neigbourTrace) && neigbourTrace != '.' && neigbourTrace != '#' && traces[neigbourTrace].Any(nt => nt.Inv() == n)));
                    if (perfectMatch != 0)
                    {
                        Repair(i, perfectMatch);
                        break;
                    }
                }

                if (repairTrace.Length != 0)
                    Debug.Line($"@{damaged[i]} =? [{string.Join(", ", repairTrace)}]" + Environment.NewLine);
            }

            // if nothing left to repair
            if (damaged.Count == damageBefore)
                break;

            else
                PrintMainboard(mainboard);
        }

        var answer1 = GetPrintCost(mainboard);

        // part2
        string answer2 = null;

        return (answer1.ToString(), answer2?.ToString());
    }

    static void PrintMainboard(char[][] mainboard)
    {
        foreach (var row in mainboard)
            Debug.Line(new string(row));
        Debug.Line();
    }

    static long GetPrintCost(char[][] repairedMainboard)
    {
        var basePrintCost = new Dictionary<char, long>()
        {
            { '|', 2 },
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13 },
        };

        return repairedMainboard
            .ToAAB2i()
            .EnumPoints()
            .Select(x => (p: x, trace: repairedMainboard.Get(x)))
            .Where(x => x.trace != '.' && x.trace != '#')
            .Sum(x => basePrintCost[x.trace] * (1 + x.p.X * 1000 + x.p.Y));
    }
}