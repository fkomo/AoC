using Ujeby.AoC.Common;
using Ujeby.Extensions;
using Ujeby.Vectors;

namespace Ujeby.AoC.App._2026_12;

[AoCPuzzle(Year = 2026, Day = 12, Answer1 = null, Answer2 = null, Skip = false)]
public class UnfathomableWorkshop : PuzzleBase
{
	protected override (string Part1, string Part2) SolvePuzzle(string[] input)
	{
		var parts = input
			.Split(string.Empty).Where(x => x.Length != 0)
			.ToArray();

		var rooms = new Dictionary<char, (char[][] Rec, char[][] Mund)>();
		for (var i = 0; i < parts.Length; i += 3)
		{
			rooms.Add(parts[i][0].Split("\"")[1][0], (parts[i + 1].ToCharMap(), parts[i + 2].ToCharMap()));

			var room = rooms.Last();
			Debug.Line($"room '{room.Key}' {room.Value.Rec.ToAAB2i().Size}");
		}

		var rec = 8;
		var roomSize = rooms.First().Value.Rec.ToAAB2i().Size;
		var workshop = new aab2i(new v2i(1), new v2i((long)System.Math.Pow(roomSize.X, rec + 1)));
        Debug.Line($"after {rec} recursions => {workshop.Size} ({(decimal)(workshop.Size.X * workshop.Size.Y) / 1024 / 1024 / 1024} GB)");

		// part1
		string answer1 = null;

		// part2
		string answer2 = null;

		return (answer1?.ToString(), answer2?.ToString());
	}
}