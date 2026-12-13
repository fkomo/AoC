using Ujeby.AoC.Common;
using Ujeby.Extensions;

namespace Ujeby.AoC.App._2026_11;

[AoCPuzzle(Year = 2026, Day = 11, Answer1 = "314247458", Answer2 = null, Skip = false)]
public class SprawlingWarehouse : PuzzleBase
{
    readonly record struct Interval
    {
        readonly public long? From;
        readonly public long? To;
        readonly public long Count;

        public Interval(long? from, long? to, long count)
        {
            if (from > to)
                throw new ArgumentException("from > to");

            From = from;
            To = to;
            Count = count;
        }

        public Interval(Interval other, long count) : this(other.From, other.To, other.Count + count)
        {
        }

        readonly public bool Contains(long value) => !(value < From) && !(value > To);
        readonly public bool Overlaps(Interval other) => !(To < other.From) && !(other.To < From);

        public Interval? Intersect(Interval other) => Overlaps(other)
            ? new Interval(From is null || other.From > From ? other.From : From, To is null || other.To < To ? other.To : To, other.Count + Count)
            : null;

        public IEnumerable<Interval> Split(Interval other)
        {
            if (Intersect(other) is not { } c)
                yield break;

            // part before the common one
            if (From != other.From && c.From > long.MinValue)
                yield return new Interval(From == c.From ? other.From : From, c.From - 1, From == c.From ? other.Count : Count);

            yield return c;

            // part after the common one
            if (To != other.To && c.To < long.MaxValue)
                yield return new Interval(c.To + 1, To == c.To ? other.To : To, To == c.To ? other.Count : Count);
        }

        public bool IsEqualTo(Interval other) => From == other.From && To == other.To;

        public override string ToString() => $"[{From}..{To}]x{Count}";
    }

    protected override (string Part1, string Part2) SolvePuzzle(string[] input)
    {
        var program = input
            .Select(x => (nums: x.ToNumArray(), accSign: x.Contains("acc +") ? 1 : -1, gt: x.Contains('>')))
            .ToArray();

        // part1
        var answer1 = RunProgram(program, 2026L);
        //var answer1 = RunProgramWithIntervals(program, new(2026, 2026, 1)).Single().From;

        // part2
        var answer2 = RunProgramWithIntervals(program, new(null, null, 1))
            .Single(x => x.Contains(2026))
            .Count;
        // 87334652654992 too low
        // 87334652654993 too low

        return (answer1.ToString(), answer2.ToString());
    }

    static Interval[] RunProgramWithIntervals((long[] nums, int accSign, bool gt)[] program, Interval startInterval)
    {
        var intervals = new List<Interval>
        {
            startInterval
        };

        for (var pi = 0; pi < program.Length; pi++)
        {
            var (nums, accSign, gt) = program[pi];
            var newIntervals = new List<Interval>();

            for (var i = 0; i < intervals.Count; i++)
            {
                if (nums.Length == 2)
                {
                    if ((gt && intervals[i].To <= nums[1]) || (!gt && intervals[i].From >= nums[1]))
                        continue;

                    var split = nums[1];
                    if (intervals[i].Contains(split))
                    {
                        if (!gt)
                        {
                            newIntervals.Add(new Interval(split, intervals[i].To, intervals[i].Count));
                            intervals[i] = new(intervals[i].From, split - 1, intervals[i].Count);
                        }
                        else
                        {
                            newIntervals.Add(new Interval(intervals[i].From, split, intervals[i].Count));
                            intervals[i] = new(split + 1, intervals[i].To, intervals[i].Count);
                        }
                    }
                }

                var from = accSign * intervals[i].From + nums[0];
                var to = accSign * intervals[i].To + nums[0];
                if (from > to)
                    (from, to) = (to, from);

                intervals[i] = new(from, to, intervals[i].Count);
            }

            intervals.AddRange(newIntervals);

            MergeDuplicitIntervals(intervals);

            // split overlaps
            while (intervals.Any(x => intervals.Any(xx => !xx.IsEqualTo(x) && x.Overlaps(xx))))
            {
                var toDelete = new List<int>();

                for (var i1 = 0; i1 < intervals.Count; i1++)
                {
                    for (var i2 = i1 + 1; i2 < intervals.Count; i2++)
                    {
                        if (!intervals[i1].Overlaps(intervals[i2]))
                            continue;

                        var split = intervals[i1].Split(intervals[i2]).ToArray();

                        toDelete.Add(i1);
                        toDelete.Add(i2);

                        intervals.AddRange(split);

                        i1 = intervals.Count;
                        break;
                    }
                }

                foreach (var d in toDelete.OrderDescending())
                    intervals.RemoveAt(d);
            }

            intervals = [.. intervals.OrderBy(x => x.From)];

            Debug.Line($"p#{pi + 1}/{program.Length} {intervals.Count} intervals (final):");
            foreach (var i in intervals)
                Debug.Line(i.ToString());
            Debug.Line();
        }

        Debug.Line($"{intervals.Count} intervals:");
        foreach (var i in intervals)
            Debug.Line(i.ToString());
        Debug.Line();

        return [.. intervals];
    }

    private static void MergeDuplicitIntervals(List<Interval> intervals)
    {
        for (var i1 = intervals.Count - 1; i1 >= 0; i1--)
        {
            for (var i2 = 0; i2 < i1; i2++)
                if (intervals[i1].IsEqualTo(intervals[i2]))
                {
                    intervals[i2] = new(intervals[i1], intervals[i2].Count);
                    intervals.RemoveAt(i1);

                    break;
                }
        }
    }

    static long RunProgram((long[] nums, int accSign, bool gt)[] program, long acc)
    {
        foreach (var (nums, accSign, gt) in program)
        {
            if (nums.Length == 2 && ((gt && acc <= nums[1]) || (!gt && acc >= nums[1])))
                continue;

            acc = accSign * acc + nums[0];
        }

        return acc;
    }
}