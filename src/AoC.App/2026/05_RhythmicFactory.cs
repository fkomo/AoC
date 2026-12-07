using Ujeby.AoC.Common;

namespace Ujeby.AoC.App._2026_05;

[AoCPuzzle(Year = 2026, Day = 05, Answer1 = "18957", Answer2 = null, Skip = false)]
public class RhythmicFactory : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var buttons = input
			.Single()
			.Split(' ')
			.Select(x => x.TrimStart('[').TrimEnd(']'))
			.ToArray();

		// part1
		var answer1 = Enumerable.Range(1, 3)
			.SelectMany(x => Ujeby.Alg.Combinatorics.PermutationsWithRep(buttons, x))
			.Select(x => GetCooktime(null, [.. x]))
			.Distinct()
			.Sum();

		// part2
		string answer2 = null;

        return (answer1.ToString(), answer2?.ToString());
	}

	static long GetCooktime(int? maxScreenLength = null, params string[] buttons)
	{
		var screen = "0";
        foreach (var btn in buttons)
		{
			if (btn[0] == '*') // mul
			{
				if (screen != "0")
					screen = CheckLength(screen, (long.Parse(screen) * long.Parse(btn[1..])).ToString(), maxScreenLength);
			}
			else if (btn[0] == '/') // div
			{
                if (screen != "0")
                    screen = (long.Parse(screen) / long.Parse(btn[1..])).ToString();
            }
            else if (btn.Contains("->")) // replace
			{
				var parts = btn.Split("->");
				
				screen = CheckLength(screen, screen.Replace(parts[0], parts[1]), maxScreenLength);
			}
			else if (btn == "oct") // to oct
			{
				screen = CheckLength(screen, Math.DecToBase(long.Parse(screen), baseString: "01234567"), maxScreenLength);
			}
			else if (btn == "bksp") // backspace
			{
				if (screen.Length == 1)
					screen = "0";
				else 
					screen = screen[..^1];
			}
			else // add
			{
				if (screen == "0")
					screen = btn;

				else
					screen = CheckLength(screen, screen + btn, maxScreenLength);
			}
        }

        return long.Parse(screen);
    }

    static string CheckLength(string oldValue, string newValue, int? maxScreenLength) => (maxScreenLength.HasValue && newValue.Length > maxScreenLength) ? oldValue : newValue;
}