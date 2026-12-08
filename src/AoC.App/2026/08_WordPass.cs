using System.Text;
using Ujeby.AoC.Common;
using Ujeby.Extensions;

namespace Ujeby.AoC.App._2026_08;

[AoCPuzzle(Year = 2026, Day = 08, Answer1 = "dqgcpfcbfqgcbvdq", Answer2 = null, Skip = false)]
public class WordPass : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var seed = input[0].Split(' ')[1];
		var pwdStart = (int)input[1].ToNumArray()[0];
        var pwdLength = (int)input[2].ToNumArray()[0];

		// part1
		var sb = new StringBuilder(seed);
		for (var step = 1; sb.Length < pwdStart + pwdLength; step++)
		{
			for (var i = step - 1; i >= 0; i--)
				sb.Append(sb[step - 1 + i]);
			
			Debug.Line(sb.ToString());
		}

        var answer1 = new string([.. sb.ToString().Skip(pwdStart - 1).Take(pwdLength)]);

		// part2
		var pwdStart2 = 100000000000000L + pwdStart;
        string answer2 = null;

		return (answer1?.ToString(), answer2?.ToString());
	}
}