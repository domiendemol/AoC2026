namespace AoC2026;

public class Day10
{
	private Dictionary<int, List<Vector2Int>> _robotStarts = new Dictionary<int, List<Vector2Int>>();
	private List<List<Path>> _regions = new List<List<Path>>();
	
	class Path
	{
		public Vector2Int pos;
		public bool isShelter;
		public int dist = 100000;
		public List<Path> neighbours = new List<Path>();

		public Path()
		{
			pos = default;
			isShelter = false;
		}
	}
	
	public (string, string) Run(List<string> input)
	{
		CreateRegions(input);
		
		// per region, find shortest path for robot to shelter
		long part1 = 1;
		for (int i = 0; i < _regions.Count; i++)
		{
			int regionTotal = _robotStarts[i].Sum(robot => FindShortestToShelter(_regions[i].Find(p=>p.pos == robot)));
			Console.WriteLine($"-> {regionTotal}");
			part1 *= regionTotal;
		}
		
		int part2 = 0;
		return (part1.ToString(), part2.ToString());
	}

	int FindShortestToShelter(Path start)
	{
		start.dist = 0;

		Path shelter = null;
		List<Path> openPaths = new List<Path>(){start};
		List<Path> visitedPaths = new List<Path>(){};

		while (openPaths.Count() > 0)
		{
			Path path = openPaths.First(); // TODO SORTED/HEURISTIC
			openPaths.Remove(path);
			visitedPaths.Add(path);
			
			if (path.isShelter) shelter = path;

			path.dist = int.Min(path.dist, path.neighbours.Min(p => p.dist) + 1);
			path.neighbours.Where(p => !visitedPaths.Contains(p)).ToList().ForEach(p => openPaths.Add(p));
		}

		Console.WriteLine(shelter.dist);
		return shelter.dist;
	}

	void CreateRegions(List<string> input)
	{
		// detect separate regions
		List<Path> region = null;
		int regionStart = 0;
		for (int i=0; i<input.Count; i++)
		{
			string line = input[i];
			if (i == 0 || string.IsNullOrEmpty(line))
			{
				regionStart = i;
				region = new List<Path>();
				_regions.Add(region);
			}

			for (int j = 0; j < line.Length; j++)
			{
				switch (line[j])
				{
					case '#':
						break;
					case '@':
						if (_robotStarts.TryGetValue(_regions.Count - 1, out var robotStarts))
							robotStarts.Add(new Vector2Int(i - regionStart, j));
						else
							_robotStarts.Add(_regions.Count - 1, new List<Vector2Int>() { new Vector2Int(i - regionStart, j) });
						region.Add(new Path(){isShelter = false, pos = new Vector2Int(i-regionStart, j)});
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
		
		// to char array?
		
		// create graph with nodes of paths and shelter
		foreach (List<Path> reg in _regions) {
			foreach (Path path in reg) {
				reg.Where(p => (p.pos-path.pos).Magnitude() == 1).ToList().ForEach(p=> path.neighbours.Add(p));
			}
		}
	}
}