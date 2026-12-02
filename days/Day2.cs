using System.Text.RegularExpressions;

namespace AoC2026;

public class Day2
{
	char[] loop =
	{
		'r', 'o', 'y', 'g', 'b', 'v'
	};
	
	public (string, string) Run(List<string> lines)
	{
		string program = lines[0];
		
		int part1 = GetDist('r', program);
		
		char[] optimProgram = OptimizeProgram(0, 0, program.ToCharArray());
		int part2 = GetDist('r', new string(optimProgram));
		
		return (part1.ToString(), part2.ToString());
	}


	char[] OptimizeProgram(int currLoopPos, int currPos, char[] program)
	{
		if (currPos == program.Length - 1) return program;
		
		// find biggest possible next distance
		for (int i = 0; i < 6; i++)
		{
			int nextIndex = (currLoopPos-i < 0) ? currLoopPos-i+6 : currLoopPos-i;
			char next = loop[nextIndex];
			if (Array.IndexOf(program, next, currPos) > 0)
			{
				// found, now swap chars
				// and do recursively, from next char in program
				program[Array.IndexOf(program, next, currPos)] = program[currPos];
				program[currPos] = next;

				return OptimizeProgram(nextIndex, currPos+1, program);
			}
		}

		return null; // won't get here
	}

	int GetDist(char currPos, string program)
	{
		int dist = 0;
		foreach (char c in program)
		{
			// c is next target
			// calc dist
			int pos = Array.IndexOf(loop, currPos);
			int nextPos = Array.IndexOf(loop, c);
			int nextDist = 0;
			if (nextPos > pos)
				nextDist = nextPos - pos;
			else if (nextPos == pos)
				nextDist = 6;
			else
				nextDist = 6-pos + nextPos;
			dist += nextDist;
			
			// Console.WriteLine($"{c} - {nextDist}");
			currPos = c;
		}

		return dist;
	}
}