using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace AoC2026;

public class Day4
{
	public (string, string) Run(List<string> lines)
	{
		int part1 = 0;
		foreach (string barcode in lines)
		{
			int t = FixAndFindMinInstructionsBFS(barcode);
			part1 += t;
		}
		
		
		StringBuilder builder = new StringBuilder();
		foreach (string barcode in lines) 
			builder.Append(barcode);
		string fullBarcode = builder.ToString();
		int part2 = FindMinInstructions(fullBarcode);

		return (part1.ToString(), part2.ToString());
	}
	
	// try all patterns from small to big
	// all starting at first color
	int FindMinInstructions(string barcode)
	{
		int patternLength = barcode.Length;
		for (int i = 1; i < barcode.Length; i++)
		{
			if (PatternMatches(barcode, barcode, i))
				return i;
		}

		return patternLength;
	}
	
	// checks if barcode is completely made up of this pattern
	// BUT replace ? by the first matched color
	// so we can quickly exclude invalid patterns (if the next occurence doesn't match this color at this index)
	bool PatternMatches(string barcode, string pattern, int patternLength)
	{
		int index = 0;
		while (index < barcode.Length)
		{
			int checkLength = Math.Min(patternLength, barcode.Length - index);

			for (int i = 0; i < checkLength; i++)
			{
				if (pattern[i] == '?' && barcode[index + i] != '?')
					pattern = pattern.ReplaceAtIndex(i, barcode[index + i]);
				if (barcode[index + i] != pattern[i] && barcode[index + i] != '?') 
					return false;
			}

			index += checkLength;
		}
		
		return true;
	}
	

	
	// BFS brute force attempt: too slow, too much memory usage
	// tries replacing all ? with one the colors, one by one
	// with few (but not enough) optimizations
	int FixAndFindMinInstructionsBFS(string origBarcode)
	{
		List<char> enumerable = origBarcode.Distinct().ToList();
		
		Queue<(string, int)> queue = new();
		queue.Enqueue((origBarcode, 0));

		int min = origBarcode.Length;
		while (queue.Count > 0)
		{
			(string, int) current = queue.Dequeue();
			string barcode = current.Item1;
			int index = current.Item2;
			
			for (int i = index; i < barcode.Length; i++)
			{
				if (PatternMatches(barcode, barcode, i + 1))
				{
					if (i + 1 < min)
					{
						min = i + 1;
						break;
					}
				}
				
				if (barcode[i] != '?') continue;

				foreach (char color in enumerable) // only try patterns with already used colors
				{
					if (color == '?') continue;

					string newBarcode = barcode.ReplaceAtIndex(i, color);
					if (PatternMatchesStrict(newBarcode, newBarcode, i+1))
					{
						if (i + 1 < min)
						{
							min = i + 1;
							break;
						}
					}
					else
					{
						queue.Enqueue((newBarcode, i+1));
					}
				}

				break; // while loop maybe?
			}
		}

		return min;
	}
	


	// checks if barcode is completely made up of this pattern
	bool PatternMatchesStrict(string barcode, string pattern, int patternLength)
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
	
	
	// checks if pattern is found at least once (not in beginning)
	bool HasPattern(string barcode, string pattern, int patternLength)
	{
		int index = patternLength;
		while (index + patternLength <= barcode.Length)
		{
			bool match = true;
			int checkLength = Math.Min(patternLength, barcode.Length - index);

			for (int i = 0; i < checkLength && match; i++)
			{
				if (barcode[index + i] != pattern[i] && barcode[index + i] != '?')
				{
					match = false;
				}
			}

			if (match) return true;

			index += 1;
		}
		
		return false;
	}
}