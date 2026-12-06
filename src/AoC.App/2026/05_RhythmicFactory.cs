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
		var answer1 =
			Ujeby.Alg.Combinatorics.PermutationsWithRep(buttons, 3)
				.Concat(Ujeby.Alg.Combinatorics.PermutationsWithRep(buttons, 2))
				.Concat(Ujeby.Alg.Combinatorics.PermutationsWithRep(buttons, 1))
				.Select(x => GetCooktime([.. x]))
				.Distinct()
				.Sum();

        // part2
        string answer2 = null;

		return (answer1.ToString(), answer2?.ToString());
	}

	static long GetCooktime(params string[] buttons)
	{
		Debug.Line();
        Debug.Line(string.Join(',', buttons) + "...");
        
		var display = "0";

        Debug.Line(" " + display);

        foreach (var btn in buttons)
		{
			if (btn[0] == '*') // mul
			{
				if (display != "0")
					display = (long.Parse(display) * long.Parse(btn[1..])).ToString();
			}
			else if (btn[0] == '/') // div
			{
                if (display != "0")
                    display = (long.Parse(display) / long.Parse(btn[1..])).ToString();
            }
            else if (btn.Contains("->"))
			{
				var parts = btn.Split("->");
				display = display.Replace(parts[0], parts[1]);
			}
			else if (btn == "oct")
			{
				display = Math.DecToBase(long.Parse(display), baseString: "01234567");
			}
			else if (btn == "bksp")
			{
				if (display.Length == 1)
					display = "0";
				else 
					display = display[..^1];
			}
			else // add
			{
				if (display == "0")
					display = btn;

				else
					display += btn;
			}

            Debug.Line(" " + display);
        }

        return long.Parse(display);
    }
}