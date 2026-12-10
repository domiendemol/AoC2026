namespace AoC2026;

public class Day8
{
	public (string, string) Run(List<string> input)
	{
		string seed = input[0].Substring(6);
		int passStart = int.Parse(input[1].Substring(16));
		int passLength = int.Parse(input[2].Substring(17));

		// part 1
		int step = 1;
		string pass = seed;
		while (pass.Length < passStart + passLength)
		{
			pass = Step(step++, pass);
		}
		string part1 = pass.Substring(passStart - 1, passLength);
		
		
		// part 2
		long salt = 100000000000000;
		string part2 = "";
		
		// we can go backwards
		// we can calc steps taken, we can find pos in that last step
		// go back every time, find previous place per char
		// until we're back in the beginning
		
		// for every final password position
		for (int i = 0; i < passLength; i++)
		{
			long pos = passStart + salt - 1 + i;
			step = GetStepsTaken(pos, seed.Length);
		
			int stepIndex = GetStepIndex(pos, step, seed.Length);

			char c = '0';
			while (step > 1 && stepIndex >= 0)
			{
				pos = step - 1 + (step - 1 - stepIndex);
				c = pass[(int)(pos % seed.Length)];
			
				// define new step to revert (and stepindex)
				step = GetStepsTaken(pos,  seed.Length);
				int newCharIndx = GetStepIndex(pos, step, seed.Length); 

				stepIndex = newCharIndx;
			}	
			
			part2 += c;
		}
		
		return (part1, part2);
	}

	// todo caching doesn't work here
	// can we calculate this without looping?
	int GetStepsTaken(long index, int seedLength)
	{
		long x = seedLength;
		int steps=0;
		while (x <= index)
			x += ++steps;
		return steps;
	}

	Dictionary<int, long> _stepLengths = new Dictionary<int, long>();
	int GetStepIndex(long index, int steps, int seedLength)
	{
		long length = 0;
		if (!_stepLengths.TryGetValue(steps, out length))
		{
			length = seedLength;
			for (int i = 1; i < steps; i++)
			{
				length += i;
			}
			_stepLengths[steps] = length;
		}

		return (int) (index - length);
	}

	string Step(int N, string pass)
	{
		for (int i = N-1; i >= 0; i--)
		{
			pass += pass[N - 1 + i];
		}

		return pass;
	}
}