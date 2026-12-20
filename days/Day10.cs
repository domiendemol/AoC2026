namespace AoC2026;

public class Day10
{
	private List<Vector2Int> _robotStarts = new List<Vector2Int>();
	private List<List<Path>> _regions = new List<List<Path>>();
	
	struct Path
	{
		public Vector2Int pos;
		public bool isShelter;
	}
	
	public (string, string) Run(List<string> input)
	{
		CreateRegions(input);
		
		int part1, part2;
		return (part1.ToString(), part2.ToString());
	}

	void CreateRegions(List<string> input)
	{
		// detect separate regions
		List<Path> region = null;
		int length = 0;
		int regionStart = 0;
		for (int i=0; i<input.Count; i++)
		{
			string line = input[i];
			if (line.Length != length)
			{
				regionStart = i;
				length = line.Length;
				region = new List<Path>();
			}

			for (int j = 0; j < line.Length; j++)
			{
				switch (line[j])
				{
					case '@':
						_robotStarts.Add(new Vector2Int(i-regionStart, j));
						break;
					case 'S':
						region.Add(new Path(){isShelter = true, pos = new Vector2Int(i-regionStart, j)});
						break;
					case '.':
						region.Add(new Path(){isShelter = false, pos = new Vector2Int(i-regionStart, j)});
						break;
				}
			}
		}
		
		// to char array
		
		// create graph with nodes of paths and shelter
		
		// parse robot start positions
	}
}