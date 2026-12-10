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
        var mainboard = input.ToCharMap(enlarge: 1, enlargeChar: '#');

        // part1
        var repaired = TryToRepair(mainboard, out v2i[] stillDamaged);
        var answer1 = PrintingCost(repaired);

        // part2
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

    static char[][] Repair(char[][] mainboard, v2i[] damaged)
    {
        Debug.Line($"traces still damaged: {damaged.Length}");

        var queue = new Queue<(v2i[] damaged, Dictionary<v2i, char> f1xed)>();

        while (queue.Count > 0)
        {
            (v2i[] damaged, Dictionary<v2i, char> f1xed) q = queue.Dequeue();


        }

        return mainboard;
    }

    static bool IsMainboardClosedYet(char[][] mainboard, Dictionary<v2i, char> f1xed)
    {



        return false;
    }

    // traces vs their possible neighbours
    readonly static Dictionary<char, Dictionary<v2i, char[]>> _traceMap = new()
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

    static char[] PossibleTraces(char[][] mainboard, v2i toFix)
    {
        var cacheKey = v2i.UpDownLeftRight.Select(x => mainboard.Get(toFix + x)).ToArray();
        
        // level 1
        if (_fixCache.TryGetValue(cacheKey, out char[] traces))
            return traces;

        // level 2
        //if (_0orMorePosibilitiesCache.TryGetValue(cacheKey, out traces))
        //    return traces;

        traces = _traceMap
            .Where(t => 
                t.Value.All(tn =>
                {
                    var n = mainboard.Get(toFix + tn.Key);
                    return n == '.' || tn.Value.Contains(n);
                }))
            .Select(x => x.Key)
            .ToArray();

        if (traces.Length == 1)
            _fixCache.Add(cacheKey, traces);

        //else
        //    _0orMorePosibilitiesCache.Add(cacheKey, traces);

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