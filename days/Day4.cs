using System.Text;

namespace AoC2026;

public class Day4
{
	// TODO REMOVE
	char[] _colors =
	{
		'r', 'o', 'y', 'g', 'b', 'v'
	};
	
	public (string, string) Run(List<string> lines)
	{
		int part1 = 0;
		foreach (string barcode in lines)
		{
			int t = !barcode.Contains('?') ? FindMinInstructions(barcode) : FixAndFindMinInstructions(barcode, barcode.Distinct());
			// Console.WriteLine($"{t}");
			part1 += t;
		}
		
		int part2 = 0;
		/*
		StringBuilder builder = new StringBuilder();
		foreach (string barcode in lines) 
			builder.Append(barcode);
		string fullBarcode = builder.ToString();
		FixAndFindMinInstructions(fullBarcode, fullBarcode.Distinct());
*/
		return (part1.ToString(), part2.ToString());
	}

	// ALTERNATIVE ROUTE
	// try building up pattern from left to right
	
	int FixAndFindMinInstructions(string barcode, IEnumerable<char> uniqueColors)
	{
		// optim: if no or only one color is known, we know the pattern is 1 color long
		List<char> enumerable = uniqueColors.ToList();
		int uniqueLetters = enumerable.Count();
		if (uniqueLetters <= 2)
			return 1; 

		// TODO can this check be done faster?
		if (!barcode.Contains('?')) return FindMinInstructions(barcode);
		
		int min = barcode.Length;
		int minI = 0;
		for (int i = 0; i < barcode.Length; i++)
		{
			if (PatternMatches(barcode, barcode, i + 1))
			{
				if (i+1 < min)
				{
					min = i+1;
					// Console.WriteLine($"{barcode} - {i+1}");
					if (i > minI + 2) break;
					minI = i;
				}
			}
			
			if (barcode[i] != '?') continue;

			// TODO 
			// this should be BFS, not DFS
			
			foreach (char color in enumerable) // only try patterns with already used colors
			{
				if (color == '?') continue;

				string newBarcode = barcode.ReplaceAtIndex(i, color);
				if (PatternMatches(newBarcode, newBarcode, i + 1))
				{
					if (i+1 < min)
					{
						min = i+1;
						minI = i;
					}
				}
				else
				{
					int t = FixAndFindMinInstructions(newBarcode, enumerable);
					if (t < min)
					{
						min = t;
						minI = i;
					}
				}

			}
		}

		return min;
	}
	
	int FindMinInstructions(string barcode)
	{
		// reduce pattern until it no longer matches
		/*
		int patternLength = barcode.Length;
		for (int i = barcode.Length-1; i > 0; i--)
		{
			if (PatternMatches(barcode, barcode, i))
				patternLength = i;
		}
		*/

		int patternLength = barcode.Length;
		for (int i = 1; i < barcode.Length; i++)
		{
			if (PatternMatches(barcode, barcode, i))
				return i;
		}

		return patternLength;
	}

	bool PatternMatches(string barcode, string pattern, int patternLength)
	{
		int index = 0;
		while (index < barcode.Length)
		{
			int checkLength = Math.Min(patternLength, barcode.Length - index);

			for (int i = 0; i < checkLength; i++)
			{
				if (barcode[index + i] != pattern[i] && barcode[index + i] != '?') return false;
			}

			index += checkLength;
		}
		
		return true;
	}
}