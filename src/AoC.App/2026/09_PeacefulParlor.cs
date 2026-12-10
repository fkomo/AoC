using System.Data;
using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_09;

[AoCPuzzle(Year = 2026, Day = 09, Answer1 = "8071106047", Answer2 = "8727748322", Skip = false)]
public class PeacefulParlor : PuzzleBase
{
    protected override (string Part1, string Part2) SolvePuzzle(string[] input)
    {
        var mainboard = input.ToCharMap(enlarge: 1, enlargeChar: '#');

        // part1
        var repaired = TryToRepair(mainboard, out v2i[] stillDamaged);
        var answer1 = PrintingCost(repaired);

        // part2
        // TODO 2026/09 p2 OPTIMIZE (~9s)
        var fullyRepaired = Repair(mainboard, stillDamaged);
        var answer2 = PrintingCost(fullyRepaired);

        return (answer1.ToString(), answer2.ToString());
    }

    static char[][] TryToRepair(char[][] mainboard, out v2i[] stillDamaged)
    {
        stillDamaged = [.. mainboard.EnumAll('.')];

        while (stillDamaged.Length > 0)
        {
            var f1xed = new List<v2i>();
            foreach (var toFix in stillDamaged)
            {
                var fix = PossibleTraces(mainboard, toFix);
                if (fix.Length != 1)
                    continue;

                mainboard.Set(toFix, fix[0]);
                f1xed.Add(toFix);
            }

            if (f1xed.Count == 0)
                break;

            stillDamaged = [.. stillDamaged.Except(f1xed)];
        }

        return mainboard;
    }

    static char[][] Repair(char[][] mainboard, v2i[] damaged)
    {
        damaged = [.. damaged.Reverse()];

        var traceCount = mainboard.ToAAB2i().Size.Area() - mainboard.EnumAll('#').Count();

        var queue = new Queue<(ReadOnlyMemory<v2i> unfixed, Dictionary<v2i, char> f1xed)>();
        queue.Enqueue((damaged, []));

        while (queue.Count > 0)
        {
            (ReadOnlyMemory<v2i> unfixed, Dictionary<v2i, char> f1xed) = queue.Dequeue();

            var fixAt = unfixed.Span[0];
            foreach (var fix in PossibleTraces(mainboard, fixAt, f1xed: f1xed))
            {
                var f1xed2 = f1xed.ToDictionary();
                f1xed2.Add(fixAt, fix);

                // check if whole mainboard is one closed loop
                if (unfixed.Length == 1 && IsClosedLoop(mainboard, f1xed2, out int visitedCount) && visitedCount == traceCount)
                {
                    // merge all fixes to final mainboard
                    foreach (var t in f1xed2)
                        mainboard.Set(t.Key, t.Value);

                    return mainboard;
                }

                // check for local loop only from current fix
                if (IsClosedLoop(mainboard, f1xed2, out _, start: fixAt))
                    continue;

                if (unfixed.Length > 1)
                    queue.Enqueue((unfixed[1..], f1xed2));
            }
        }

        return mainboard;
    }

    readonly static Dictionary<char, v2i[]> _traceMap = new()
    {
        { '|', [v2i.Up, v2i.Down] },
        { '-', [v2i.Left, v2i.Right] },
        { 'F', [v2i.Right, v2i.Up] },
        { '7', [v2i.Left, v2i.Up] },
        { 'L', [v2i.Right, v2i.Down] },
        { 'J', [v2i.Left, v2i.Down] },
    };

    static bool IsClosedLoop(char[][] mainboard, Dictionary<v2i, char> f1xed, out int visitedCount, v2i? start = null)
    {
        visitedCount = 0;

        start ??= new v2i(1);
        var visited = new HashSet<v2i>
        {
            start.Value
        };

        var next = start.Value;
        while (true)
        {
            if (!f1xed.TryGetValue(next, out char t))
                t = mainboard.Get(next);

            if (!_traceMap.TryGetValue(t, out v2i[] nextSteps))
                return false;

            var nextStep = nextSteps.FirstOrDefault(x => visited.Add(x + next));
            if (nextStep == v2i.Zero) // all next steps are already visited - loop found ? still maybe local only
                break;

            next += nextStep;
        }

        visitedCount = visited.Count;

        return true;
    }

    // traces vs their possible neighbours
    readonly static Dictionary<char, Dictionary<v2i, char[]>> _traceNeigbourMap = new()
    {
        {
            '|',
            new Dictionary<v2i, char[]>
            {
                { v2i.Up,    ['|', 'L', 'J'] },
                { v2i.Down,  ['|', 'F', '7'] },
                { v2i.Left,  ['#', '|', '7', 'J'] },
                { v2i.Right, ['#', '|', 'F', 'L'] },
            }
        },
        {
            '-',
            new Dictionary<v2i, char[]>
            {
                { v2i.Up,    ['#', '-', 'F', '7'] },
                { v2i.Down,  ['#', '-', 'L', 'J'] },
                { v2i.Left,  ['-', 'F', 'L'] },
                { v2i.Right, ['-', '7', 'J'] }
            }
        },
        {
            'F',
            new Dictionary<v2i, char[]>
            {
                { v2i.Up,    ['|', 'J', 'L'] },
                { v2i.Down,  ['#', '-', 'L', 'J'] },
                { v2i.Left,  ['#', '|', '7', 'J'] },
                { v2i.Right, ['-', 'J', '7'] },
            }
        },
        {
            '7',
            new Dictionary<v2i, char[]>
            {
                { v2i.Up,    ['|', 'L', 'J'] },
                { v2i.Down,  ['#', '-', 'L', 'J'] },
                { v2i.Left,  ['-', 'L', 'F'] },
                { v2i.Right, ['#', '|', 'F', 'L' ] },
            }
        },
        {
            'L',
            new Dictionary<v2i, char[]>
            {
                { v2i.Up,    ['#', '-', 'F', '7'] },
                { v2i.Down,  ['|', 'F', '7'] },
                { v2i.Left,  ['#', '|', '7', 'J'] },
                { v2i.Right, ['-', 'J', '7'] },
            }
        },
        {
            'J',
            new Dictionary<v2i, char[]>
            {
                { v2i.Up,    ['#', '-', 'F', '7'] },
                { v2i.Down,  ['|', '7', 'F'] },
                { v2i.Left,  ['-', 'L', 'F'] },
                { v2i.Right, ['#', '|', 'F', 'L'] },
            }
        },
    };

    readonly static Dictionary<string, char[]> _fixCache = [];

    static char GetAt(v2i at, char[][] mainboard, Dictionary<v2i, char> f1xed = null)
    {
        var n = mainboard.Get(at);
        if (f1xed != null && n == '.' && !f1xed.TryGetValue(at, out n))
            n = '.';

        return n;
    }

    static char[] PossibleTraces(char[][] mainboard, v2i toFix, Dictionary<v2i, char> f1xed = null)
    {
        char[] cacheKey = [.. v2i.UpDownLeftRight.Select(x => GetAt(toFix + x, mainboard, f1xed: f1xed))];

        var cacheLookup = _fixCache.GetAlternateLookup<ReadOnlySpan<char>>();
        if (cacheLookup.TryGetValue(cacheKey, out char[] traces))
            return traces;

        traces = _traceNeigbourMap
            .Where(t => 
                t.Value.All(tn =>
                {
                    var n = GetAt(toFix + tn.Key, mainboard, f1xed: f1xed);
                    return n == '.' || tn.Value.Contains(n);
                }))
            .Select(x => x.Key)
            .ToArray();

        if (traces.Length == 1)
            cacheLookup[cacheKey] = traces;

        return traces;
    }

    readonly static Dictionary<char, long> _basePrintingCost = new()
    {
        { '|', 2 },
        { '-', 3 },
        { 'F', 5 },
        { '7', 7 },
        { 'L', 11 },
        { 'J', 13 },
    };

    static long PrintingCost(char[][] repairedMainboard)
    {
        var withoutBorder = repairedMainboard
            .TakeSub(new v2i(1), new v2i(repairedMainboard.Length - 2));

        return withoutBorder
            .ToAAB2i()
            .EnumPoints()
            .Select(x => (p: x, trace: withoutBorder.Get(x)))
            .Where(x => x.trace != '.' && x.trace != '#')
            .Sum(x => _basePrintingCost[x.trace] * (1 + x.p.X * 1000 + x.p.Y));
    }
}