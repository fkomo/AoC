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
        // TODO 2026/09 p2 OPTIMIZE (~37s)
        var fullyRepaired = Repair(mainboard, stillDamaged);
        var answer2 = PrintingCost(fullyRepaired);

        return (answer1.ToString(), answer2.ToString());
    }

    static char[][] TryToRepair(char[][] mainboard, out v2i[] stillDamaged)
    {
        stillDamaged = [.. mainboard.EnumAll('.')];

        Debug.Line($"traces damaged: {stillDamaged.Length}/{mainboard.Length * mainboard.Length}");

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

        Debug.Line($"{nameof(_fixCache)}.Count: {_fixCache.Count}");
        Debug.Line($"{nameof(_0orMorePosibilitiesCache)}.Count: {_0orMorePosibilitiesCache.Count}");

        return mainboard;
    }

    static char[][] Repair(char[][] mainboard, v2i[] toFix)
    {
        Debug.Line($"traces still damaged: {toFix.Length}");

        var queue = new Queue<(v2i[] damaged, Dictionary<v2i, char> f1xed)>();

        queue.Enqueue((toFix, []));

        while (queue.Count > 0)
        {
            (v2i[] damaged, Dictionary<v2i, char> f1xed) = queue.Dequeue();

            var fixedAt = damaged.Last();
            foreach (var pt in PossibleTraces(mainboard, fixedAt, f1xed: f1xed))
            {
                var f1xed2 = f1xed.ToDictionary();
                f1xed2.Add(fixedAt, pt);

                if (CheckClosedLoop(mainboard, f1xed2, out bool visitedAll) && visitedAll)
                    return Merge(mainboard, f1xed2);

                // check for local loop only
                if (CheckClosedLoop(mainboard, f1xed2, out _, at: fixedAt))
                    continue;

                if (damaged.Length == 1)
                    continue;

                queue.Enqueue((damaged[..^1], f1xed2));

                Debug.LineTs($"queue#{queue.Count} {nameof(_fixCache)}#{_fixCache.Count} {nameof(_0orMorePosibilitiesCache)}#{_0orMorePosibilitiesCache.Count}", ifElapsed: 10);
            }
        }

        return mainboard;
    }

    static char[][] Merge(char[][] mainboard, Dictionary<v2i, char> f1xed)
    {
        var merged = mainboard.Copy();

        foreach (var trace in f1xed)
            merged.Set(trace.Key, trace.Value);

        return merged;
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

    static bool CheckClosedLoop(char[][] mainboard, Dictionary<v2i, char> f1xed, out bool visitedAll, v2i? at = null)
    {
        visitedAll = false;
        if (!at.HasValue && mainboard.EnumAll('.').Count() != f1xed.Count)
            return false;

        var start = at ?? new v2i(1);
        var visited = new HashSet<v2i>
        {
            start
        };

        var next = start;
        while (true)
        {
            if (!f1xed.TryGetValue(next, out char t))
                t = mainboard.Get(next);

            if (!_traceMap.TryGetValue(t, out v2i[] nextSteps))
                return false;

            var nextStep = nextSteps.FirstOrDefault(x => visited.Add(x + next));
            if (nextStep == v2i.Zero) // all next steps are already visited -> local loop or back at start
                break;

            next += nextStep;
        }

        visitedAll = visited.Count == (mainboard.ToAAB2i().Size.Area() - mainboard.EnumAll('#').Count());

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

    readonly static Dictionary<char[], char[]> _fixCache = [];
    readonly static Dictionary<char[], char[]> _0orMorePosibilitiesCache = [];

    static char GetAt(v2i at, char[][] mainboard, Dictionary<v2i, char> f1xed = null)
    {
        var n = mainboard.Get(at);
        if (f1xed != null && n == '.' && !f1xed.TryGetValue(at, out n))
            n = '.';

        return n;
    }

    static char[] PossibleTraces(char[][] mainboard, v2i toFix, Dictionary<v2i, char> f1xed = null)
    {
        var cacheKey = v2i.UpDownLeftRight
            .Select(x => GetAt(toFix + x, mainboard, f1xed: f1xed))
            .ToArray();
        
        // level 1
        if (_fixCache.TryGetValue(cacheKey, out char[] traces))
            return traces;

        // level 2
        if (_0orMorePosibilitiesCache.TryGetValue(cacheKey, out traces))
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
            _fixCache.Add(cacheKey, traces);

        else
            _0orMorePosibilitiesCache.Add(cacheKey, traces);

        return traces;
    }

    static void DebugMainboard(char[][] mainboard)
    {
#if DEBUG
        foreach (var row in mainboard)
            Debug.Line(new string(row));
        Debug.Line();
#endif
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