using Ujeby.AoC.Common;

namespace Ujeby.AoC.App._2026_05;

[AoCPuzzle(Year = 2026, Day = 05, Answer1 = "18957", Answer2 = "40767683", Skip = false)]
public class RhythmicFactory : PuzzleBase
{
    protected override (string Part1, string Part2) SolvePuzzle(string[] input)
    {
        var buttons = input
            .Single()
            .Split(' ')
            .Select(Button.FromString)
            .ToArray();

        // part1
        var answer1 = Enumerable.Range(1, 3)
            .SelectMany(x => Ujeby.Alg.Combinatorics.PermutationsWithRep(buttons, x))
            .Select(x => GetCookTimeSimple([.. x]))
            .Distinct()
            .Sum();

        // part2
        var answer2 = GetSumOfEveryReachable(buttons);

        return (answer1.ToString(), answer2.ToString());
    }

    enum ButtonType
    {
        Add,
        Mul,
        Div,
        Replace,
        Oct,
        Backspace
    }

    record class Button(ButtonType Type, int[] Args = null)
    {
        public static Button FromString(string btn)
        {
            btn = btn.Trim('[', ']');

            if (btn[0] == '*')
                return new Button(ButtonType.Mul, [btn[1] - '0']);

            if (btn[0] == '/')
                return new Button(ButtonType.Div, [btn[1] - '0']);

            if (btn[0] == 'o')
                return new Button(ButtonType.Oct);

            if (btn[0] == 'b')
                return new Button(ButtonType.Backspace);

            if (btn.Length > 1 && btn[1] == '-')
                return new Button(ButtonType.Replace, [btn[0] - '0', btn[3] - '0']);

            return new Button(ButtonType.Add, [btn[0] - '0']);
        }

        public int Press(int screenValue, string screen)
        {
            switch (Type)
            {
                case ButtonType.Mul:
                    screenValue = (screenValue != 0) ? screenValue * Args[0] : screenValue;
                    break;

                case ButtonType.Div:
                    screenValue = (screenValue != 0) ? screenValue / Args[0] : screenValue;
                    break;

                case ButtonType.Replace:
                    screenValue = int.Parse(screen.Replace((char)('0' + Args[0]), (char)('0' + Args[1])));
                    break;

                case ButtonType.Oct:
                    screenValue = int.Parse(Math.DecToBase(screenValue, baseString: Math.OctSet));
                    break;

                case ButtonType.Backspace:
                    screenValue = screenValue == 0 ? 0 : screenValue / 10;
                    break;

                case ButtonType.Add:
                    screenValue = screenValue * 10 + Args[0];
                    break;
            }

            return screenValue;
        }
    }

    static int GetCookTimeSimple(params Button[] buttons)
    {
        var screenValue = 0;
        var screen = screenValue.ToString();

        foreach (var btn in buttons)
        {
            screenValue = btn.Press(screenValue, screen);
            screen = screenValue.ToString();
        }

        return screenValue;
    }

    static long GetSumOfEveryReachable(Button[] buttons)
    {
        var all = new HashSet<int>();

        var queue = new Queue<(int screenValue, string screen)>();
        queue.Enqueue((0, "0"));

        while (queue.Count > 0)
        {
            var (screenValue, screen) = queue.Dequeue();

            foreach (var btn in buttons)
            {
                var newScreenValue = btn.Press(screenValue, screen);

                if (newScreenValue.ToString().Length > 4) // max display size
                    continue;

                // redundant paths
                if (newScreenValue == 0 || !all.Add(newScreenValue))
                    continue;

                queue.Enqueue((newScreenValue, newScreenValue.ToString()));
            }
        }

        return all.Sum();
    }
}