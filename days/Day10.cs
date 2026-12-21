namespace AoC2026;

public class Day10
{
	private Dictionary<int, List<Vector2Int>> _robotStarts = new Dictionary<int, List<Vector2Int>>();
	private Dictionary<int, List<Vector2Int>> _shelters = new Dictionary<int, List<Vector2Int>>();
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

		public Path GetNeighbour(Vector2Int dir)
		{
			return neighbours.FirstOrDefault(n => n.pos.Equals(pos + dir), this);
		}
	}
	
	public (string, string) Run(List<string> input)
	{
		CreateRegions(input);
		
		// per region, find shortest path for robot to shelter
		long part1 = Part1();
		
		long part2 = Part2();
		
		return (part1.ToString(), part2.ToString());
	}

	long Part2()
	{
		long total = 1;
		for (int i = 0; i < _regions.Count; i++)
		{
			List<Vector2Int> shortestPath = FindShortestCommonPath(_regions[i], i);
			// TODO print every step
			total += shortestPath.Count;
		}
		
		return total;
	}

	List<Vector2Int> FindShortestCommonPath(List<Path> region, int regionIndex)
	{
		// for all robots at the same time:
		// try all 4 directions (prune as much as we can)

		List<Path> robots = _robotStarts[regionIndex].Select(robot => GetRobot(regionIndex, robot)).ToList();
		PriorityQueue<(List<Path>, List<Vector2Int>), int> queue = new PriorityQueue<(List<Path>, List<Vector2Int>), int>();
		queue.Enqueue((robots, new List<Vector2Int>()), 0);
		
		while (queue.Count > 0)
		{
			var tuple = queue.Dequeue();
			var paths = tuple.Item1;

			int dist = paths.Sum(p => p.dist);
			if (dist == 0)
			{
				Console.WriteLine(string.Join(", ", tuple.Item2));
				return tuple.Item2;
			}
			
			// try all 4 directions
			// priority = new combined cost to shelters
			for (int i = 0; i < Vector2Int.dirs.Length; i++)
			{
				List<Path> newPaths = paths.Select(p => p.GetNeighbour(Vector2Int.dirs[i])).ToList();
				if (newPaths.SequenceEqual(paths)) continue;
				
				queue.Enqueue((newPaths, tuple.Item2.Append(Vector2Int.dirs[i]).ToList()), newPaths.Sum(p=>p.dist));
			}
		}

		return null;
	}
	
	Path GetRobot(int region, Vector2Int robotPos) =>  _regions[region].Find(p => p.pos == robotPos)!;
	
	long Part1()
	{
		long part1 = 1;
		for (int i = 0; i < _regions.Count; i++)
		{
			// for every path, calc dist to shelter
			_shelters[i].ForEach(shelter => CalculateDistsFromShelter(_regions[i].Find(p=>p.pos == shelter)!));
			part1 *= _robotStarts[i].Sum(robot => _regions[i].Find(p=>p.pos == robot)!.dist);
		}
		return part1;
	}

	void CalculateDistsFromShelter(Path start)
	{
		start.dist = 0;
		List<Path> openPaths = new List<Path>(){start};
		List<Path> visitedPaths = new List<Path>(){};

		while (openPaths.Any())
		{
			Path path = openPaths.First(); // TODO SORTED/HEURISTIC?
			openPaths.RemoveAt(0);
			visitedPaths.Add(path);
			
			path.dist = int.Min(path.dist, path.neighbours.Min(p => p.dist) + 1);
			openPaths.AddRange(path.neighbours.Where(p => !visitedPaths.Contains(p)));
		} 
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
					case '@':
						if (_robotStarts.TryGetValue(_regions.Count - 1, out var robotStarts))
							robotStarts.Add(new Vector2Int(i - regionStart, j));
						else
							_robotStarts.Add(_regions.Count - 1, new List<Vector2Int>() { new Vector2Int(i - regionStart, j) });
						region.Add(new Path(){isShelter = false, pos = new Vector2Int(i-regionStart, j)});
						break;
					case 'S':
						region.Add(new Path(){isShelter = true, pos = new Vector2Int(i-regionStart, j)});
						if (_shelters.TryGetValue(_regions.Count - 1, out var shelters))
							shelters.Add(new Vector2Int(i - regionStart, j));
						else
							_shelters.Add(_regions.Count - 1, new List<Vector2Int>() { new Vector2Int(i - regionStart, j) });
						break;
					case '.':
						region.Add(new Path(){isShelter = false, pos = new Vector2Int(i-regionStart, j)});
						break;
				}
			}
		}
		
		// create graph with nodes of paths and shelter
		foreach (List<Path> reg in _regions) {
			foreach (Path path in reg) {
				reg.Where(p => (p.pos-path.pos).Magnitude() == 1).ToList().ForEach(p=> path.neighbours.Add(p));
			}
		}
	}
}