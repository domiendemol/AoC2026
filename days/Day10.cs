using System.Runtime.CompilerServices;

namespace AoC2026;

public class Day10
{
	private Dictionary<int, List<Vector2Int>> _robotStarts = new Dictionary<int, List<Vector2Int>>();
	private Dictionary<int, List<Vector2Int>> _shelters = new Dictionary<int, List<Vector2Int>>();
	private List<List<Path>> _regions = new List<List<Path>>();
	
	// hash, steps to get there
	private Dictionary<int, int> _pathCache = new Dictionary<int, int>();
	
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
			total *= shortestPath.Count;
		}
		
		return total;
	}

	// TODO return minimum
	// TODO how far do we need to go?
	// for all robots at the same time:
	// try all 4 directions (prune as much as we can)
	List<Vector2Int> FindShortestCommonPath(List<Path> region, int regionIndex)
	{
		int minResult = int.MaxValue;
		List<Vector2Int> result = new List<Vector2Int>();
		
		List<Path> robots = _robotStarts[regionIndex].Select(robot => GetRobot(regionIndex, robot)).ToList();
		
		PriorityQueue<(List<Path> paths, List<Vector2Int> steps), int> queue = new PriorityQueue<(List<Path>, List<Vector2Int>), int>();
		queue.Enqueue((robots, new List<Vector2Int>()), 0);
		
		while (queue.Count > 0)
		{
			var tuple = queue.Dequeue();
			var paths = tuple.paths;

			int dist = paths.Max(p => p.dist);
			if (dist == 0)
			{
				Console.WriteLine($"SOLUTION: ({tuple.steps.Count}) " + string.Join(", ", tuple.steps));
				if (tuple.steps.Count < minResult)
				{
					minResult = tuple.steps.Count;
					result = tuple.steps;
				}
				continue;
				//PrintRobotPaths(regionIndex, tuple.steps);
			}
			
			if (tuple.steps.Count + dist >= minResult) continue;

			if (!_pathCache.TryAdd(HashPaths(tuple.paths), tuple.steps.Count))
			{
				//if (_pathCache[HashPaths(tuple.paths)] < tuple.steps.Count) continue;
				_pathCache[HashPaths(tuple.paths)] = tuple.steps.Count;
			}
			
			// try all 4 directions
			// priority = new combined cost to shelters
			for (int i = 0; i < Vector2Int.dirs.Length; i++)
			{
				List<Path> newPaths = paths.Select(p => p.GetNeighbour(Vector2Int.dirs[i])).ToList();
				if (newPaths.SequenceEqual(paths)) continue;

				// TODO something not right yet here
				// for example 2 I get 18 with this cache, and 17 with
				// but result should be 16
				//if (_pathCache.TryGetValue(HashPaths(newPaths), out int prevSteps) && prevSteps <= tuple.steps.Count) continue;

				// TODO which heuristic function to use?
				// - max dist to shelter?
				// - combined dist to shelter?
				// - adding the length of path so far?
				int order = tuple.steps.Count + newPaths.Max(p => p.dist);
				queue.Enqueue((newPaths, tuple.steps.Append(Vector2Int.dirs[i]).ToList()), order);
			}
		}

		return result;
	}
	
	Path GetRobot(int region, Vector2Int robotPos) =>  _regions[region].Find(p => p.pos == robotPos)!;

	void PrintRobotPaths(int regionIndex, List<Vector2Int> steps)
	{
		var robots = _robotStarts[regionIndex].Select(robot => GetRobot(regionIndex, robot)).ToList();
		
		foreach (var step in steps)
		{
			robots = robots.Select(r => r.GetNeighbour(step)).ToList();
			PrintRegion(regionIndex, robots);
			
			Thread.Sleep(150);
		}
	}
	
	void PrintRegion(int regionIndex, List<Path> robotPositions)
	{
		int xMax = _regions[regionIndex].Max(r => r.pos.x);
		int yMin = _regions[regionIndex].Min(r => r.pos.y);
		int yMax = _regions[regionIndex].Max(r => r.pos.y);

		for (int i = 0; i <= xMax+1; i++)
		{
			for (int j = yMin-1; j <= yMax+1; j++)
			{
				if (robotPositions.Any(p => p.pos.Equals(new Vector2Int(i, j))))
					Console.Write('@');
				else if (_shelters[regionIndex].Contains(new Vector2Int(i, j)))
					Console.Write('.');
				else if (_regions[regionIndex].Any(p => p.pos == new Vector2Int(i, j)))
					Console.Write('.');
				else
					Console.Write('#');
			}
			Console.WriteLine();
		}
		Console.WriteLine();
	}
	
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
			Path path = openPaths.First(); 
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

	int HashPaths(List<Path> paths)
	{
		int hash = 0;
		for (int i = 0; i < paths.Count; i++)
		{
			hash += (int) Math.Pow(10000, i) * ((100 * paths[i].pos.x) + paths[i].pos.y);
		}
		return hash;
	}
}