namespace Ujeby.AoC.Common
{
	public static class Debug
	{
		public const string DateTimeFormat = "yyyy-MM-dd_HH:mm:ss.fff";

		static DateTime _lastLineTs = DateTime.MinValue;

		public static void LineTs(string lineText = null, ConsoleColor textColor = ConsoleColor.White, int ifElapsed = 10)
		{
			if (DateTime.Now.Subtract(_lastLineTs).TotalSeconds < ifElapsed)
				return;

            Line($"[{DateTime.Now:HH:mm:ss}]: " + lineText, textColor);
			_lastLineTs = DateTime.Now;
		}

		public static void Line(string lineText = null, ConsoleColor textColor = ConsoleColor.White)
		{
#if DEBUG
			Console.ForegroundColor = textColor;
			Console.WriteLine(lineText);
			Console.ForegroundColor = ConsoleColor.White;
#endif
		}

		public static void Text(string text,
			ConsoleColor textColor = ConsoleColor.White)
		{
#if DEBUG
			Console.ForegroundColor = textColor;
			Console.Write(text);
			Console.ForegroundColor = ConsoleColor.White;
#endif
		}
	}
}