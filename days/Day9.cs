namespace AoC2026;

public class Day9
{ 
	static Vector2Int up = new Vector2Int(-1, 0);
	static Vector2Int down = new Vector2Int(1, 0);
	static Vector2Int left = new Vector2Int(0, -1);
	static Vector2Int right = new Vector2Int(0, 1);
	static char[] allChars = {'-', 'F', 'J', '7', 'L', '|'};
	
	static int attempts = 0;
	static int cacheHits = 0;

	private int _maxLength;
	
	private bool _cachingPath = false;
	private List<Vector2Int> _cachedPath = new();
	List<List<Vector2Int>> _pointClusters = new List<List<Vector2Int>>();
	// cluster (list of points) -> list of dicts of options 
	Dictionary<List<Vector2Int>, List<Dictionary<Vector2Int, List<Vector2Int>>>> _allClusterOptions = new Dictionary<List<Vector2Int>, List<Dictionary<Vector2Int, List<Vector2Int>>>>();

	
	Dictionary<Vector2Int, List<Vector2Int>> _patchCache = new Dictionary<Vector2Int, List<Vector2Int>>();
	
	public (string, string) Run(List<string> input)
	{
		char[,] charGrid = Utils.ToCharArray(input);
		List<Vector2Int>[,] grid = ToDirectionalGrid(charGrid);
		
		// PART 1
		Fill(grid);
		charGrid = ToCharGrid(grid); 
		long part1 = CalcPrintTime(charGrid);

		Utils.PrintCharArray(charGrid);
		
		
		// PART 2
		// follow path, keep circuit length
		// try making it longer and longer until stuck, then backtrack
		List<Vector2Int> path = new List<Vector2Int>(grid.GetLength(0)*grid.GetLength(1));{};
		_maxLength = charGrid.Cast<char>().Count(c => c != '#');

		
		// 1) find point clusters
		FindPointClusters(grid);
		Console.WriteLine($"Found {_pointClusters.Count} clusters, {_pointClusters.Sum(pc => pc.Count)} points");
		
		// 2) find all options
		FindPointClustersOptions(grid);
		Console.WriteLine($"Found {_allClusterOptions.Sum(co => co.Value.Count)} cluster options");
		foreach (var clusterOption in _allClusterOptions)
		{
			if (clusterOption.Key.Count == 9)
			{
				List<Vector2Int> cluster = clusterOption.Key;
				foreach (var dict in clusterOption.Value)
				{
					foreach (var kvp in dict)
					{
						grid[kvp.Key.x,  kvp.Key.y] = kvp.Value;
					}
					//Console.WriteLine("cluster option:");
					//Utils.PrintCharArray(ToCharGrid(grid));
				}
			}
		}
		
		// loop all neighbours cleanly connecting to dots
		for (int i = 0; i < grid.GetLength(0); i++) {
			for (int j = 0; j < grid.GetLength(1); j++) {
				if (grid[i, j].Count != 4) continue;
				var neighbours = Utils.GetNeighbours(grid, new Vector2Int(i,j))
								.Where(nb => grid[nb.x, nb.y].Count != 4)
								.Where(nb => IsValidNeighbour(new Vector2Int(i,j), nb, grid[i,j], grid[nb.x, nb.y]));
				foreach (var neighbour in neighbours)
				{
					ConnectSmallCiruits((List<Vector2Int>[,])grid.Clone(), neighbour, new List<Vector2Int>(){neighbour});
				}
			}
		}
		Console.WriteLine($"Found {_patchCache.Count} small paths");

		
		// 3) loop all these options and validate closed circuit (with ConnectCircuitDFS)
		bool connected = ConnectCircuit(grid, 0);
		
		
		// ConnectCircuitDFS(grid, maxLength,new Vector2Int(0, 0), new Vector2Int(0, 0), path);
		
		charGrid = ToCharGrid(grid); 
		long part2 = CalcPrintTime(charGrid);

		Utils.PrintCharArray(charGrid);
		
		return (part1.ToString(), part2.ToString());
	}

	// recursive / DFS, per cluster
	bool ConnectCircuit(List<Vector2Int>[,] grid, int depth)
	{
		if (depth >= _pointClusters.Count)
		{
			// all point values set, test if it's good
			List<Vector2Int> path = new List<Vector2Int>(_maxLength);
			return _maxLength == ConnectCircuitDFS(grid, _maxLength,new Vector2Int(0, 0), new Vector2Int(0, 0), path);
		}
		
		var cluster = _pointClusters[depth];
		
		// loop cluster options
		foreach (var clusterOption in _allClusterOptions[cluster])
		{
			foreach (var kvp in clusterOption) {
				grid[kvp.Key.x, kvp.Key.y] = kvp.Value;
			}
			
			bool connected = ConnectCircuit(grid, depth + 1);
			if (connected) return true;
		}

		return false;
	}
	
	void FindPointClusters(List<Vector2Int>[,] grid)
	{
		LinkedList<Vector2Int> queue = new LinkedList<Vector2Int>();
		List<Vector2Int> processed = new List<Vector2Int>();
		
		// enqueue all dots
		// but always put neighbours in front queue
		for (int i = 0; i < grid.GetLength(0); i++) {
			for (int j = 0; j < grid.GetLength(1); j++) {
				if (grid[i, j].Count != 4) continue;
				queue.AddLast(new Vector2Int(i, j));
			}
		}

		while (queue.Count != 0)
		{
			Vector2Int point = queue.First.Value;
			queue.RemoveFirst();
			if (processed.Contains(point)) continue;
			
			var nb = Utils.GetNeighbours(grid, point).Where(n => grid[n.x, n.y].Count == 4).ToList();
			List<Vector2Int> cluster = _pointClusters.FirstOrDefault(list => list.Any(p => nb.Contains(p)), null);
			if (cluster == null) 
				_pointClusters.Add(new List<Vector2Int>(){point});
			else
				cluster.Add(point);
			
			nb.ForEach(n => queue.AddFirst(n));
			processed.Add(point);
		}
	}

	void FindPointClustersOptions(List<Vector2Int>[,] origGrid)
	{
		foreach (var pointCluster in _pointClusters)
		{
			List<Vector2Int>[,] grid = origGrid.Clone() as List<Vector2Int>[,];
			FindPointClusterOptions(grid, pointCluster, 0);
		}
	}

	// For one point cluster
	// DFS / recursive
	void FindPointClusterOptions(List<Vector2Int>[,] grid, List<Vector2Int> pointCluster, int index)
	{
		if (index >= pointCluster.Count)
		{
			// inner loop detection
			// TODO need to check loops for all (or most points)?
			for (int i = 0; i < pointCluster.Count; i += 2)
			{
				Vector2Int start = pointCluster[i];
				Vector2Int point = start;
				Vector2Int prevPoint = start;
				int steps = 0;
				bool loop = false;
				while (steps++ < pointCluster.Count && point != new Vector2Int(0, 0) && !loop)
				{
					// follow 
					Vector2Int newPoint = pointCluster.Find(p => grid[point.x, point.y].Select(dir => dir + point).Contains(p) && p != prevPoint);
					if (newPoint == start) loop = true;
					prevPoint = point;
					point = newPoint;
				}
				if (loop) return;				
				
			}

			
			if (!_allClusterOptions.TryGetValue(pointCluster,  out List<Dictionary<Vector2Int, List<Vector2Int>>> clusterOptions))
				clusterOptions = new List<Dictionary<Vector2Int, List<Vector2Int>>>();
						
			Dictionary<Vector2Int, List<Vector2Int>> clusterOption =  new Dictionary<Vector2Int, List<Vector2Int>>();
			pointCluster.ForEach(pnt => clusterOption.Add(pnt, grid[pnt.x, pnt.y]));
			clusterOptions.Add(clusterOption);
						
			if (!_allClusterOptions.ContainsKey(pointCluster)) _allClusterOptions.Add(pointCluster, clusterOptions);
			return;
		}
		
		Vector2Int pos = pointCluster[index];
		// loop valid options
		var options = GetValidOptions(grid, pos);
		foreach (var option in options)
		{
			List<Vector2Int> orig = grid[pos.x, pos.y];
			// set grid value
			grid[pos.x , pos.y] = option;
			// call recursive function
			FindPointClusterOptions(grid, pointCluster, index+1);
			// reset value
			grid[pos.x, pos.y] = orig;
		}
	}

	int ConnectSmallCiruits(List<Vector2Int>[,] grid, Vector2Int pos, IEnumerable<Vector2Int> path)
	{
		int max = path.Count();
		if (pos == new Vector2Int(0, 0)) return max;
		
		_cachedPath.Add(pos);
		
		var nb = Utils.GetNeighbours(grid, pos, false).Where(x => !path.Contains(x)).ToList();
		
		foreach (var nextPos in nb)
		{
			if (!grid[pos.x, pos.y].Contains(nextPos - pos)) continue; // not in direction of char 
			if (grid[nextPos.x, nextPos.y].Count == 4) continue;       // .
			
			if ((nextPos - pos == down && grid[nextPos.x, nextPos.y].Contains(up) && grid[pos.x, pos.y].Contains(down)) ||
			    (nextPos - pos == up && grid[nextPos.x, nextPos.y].Contains(down) && grid[pos.x, pos.y].Contains(up)) ||
			    (nextPos - pos == left && grid[nextPos.x, nextPos.y].Contains(right) && grid[pos.x, pos.y].Contains(left)) ||
			    (nextPos - pos == right && grid[nextPos.x, nextPos.y].Contains(left) && grid[pos.x, pos.y].Contains(right)))
			{
				int newLength = ConnectSmallCiruits(grid, nextPos, path.Append(nextPos));
				if (newLength > max) max = newLength;
			}
		}

		StopCaching(path.ToList());
		return max;
	}
	
	int ConnectCircuitDFS(List<Vector2Int>[,] grid, int limit, Vector2Int pos, Vector2Int prevPos, IEnumerable<Vector2Int> path)
	{
		int max = path.Count();
		if (max == limit && pos == new Vector2Int(0, 0))
		{
			Console.WriteLine("LOOPED " + string.Join(' ', path));
			Utils.PrintCharArray(ToCharGrid(grid));
			return max;
		} 
		if (max == limit && pos != new Vector2Int(0,0)) return 0;
		if (pos.Magnitude() > 2 && path.Contains(new Vector2Int(1, 0)) && path.Contains(new Vector2Int(0, 1))) return 0;
		if (limit - max < pos.x + pos.y) return 0; // we're never going to reach the start again in time
		if (pos == new Vector2Int(0,0) && path.Count() > 1 && path.Count() < limit) return 0;		
		
		if (path.Count() == 0 && ++attempts % 1 == 0) Console.WriteLine($"Attempt {attempts}");
		
		if (_patchCache.TryGetValue(pos, out var nextPath))
		{
			nextPath = nextPath.GetRange(1, nextPath.Count - 1);
			if (!nextPath.Any(x => path.Contains(x)))
			{
				path = path.Concat(nextPath).ToList();
				pos = path.Last();
				max = path.Count();
				if (cacheHits++ % 1000 == 0) Console.WriteLine($"cache hits: {cacheHits}");
			}
			// else Console.WriteLine("test"); // inner loop, stop early
		}
		
		var nb = Utils.GetNeighbours(grid, pos, false).Where(x => !path.Contains(x));
		
		foreach (var nextPos in nb)
		{
			if (!grid[pos.x, pos.y].Contains(nextPos - pos)) continue; // not in direction of char 
			if ((nextPos - pos == down && grid[nextPos.x, nextPos.y].Contains(up) && grid[pos.x, pos.y].Contains(down)) ||
			    (nextPos - pos == up && grid[nextPos.x, nextPos.y].Contains(down) && grid[pos.x, pos.y].Contains(up)) ||
			    (nextPos - pos == left && grid[nextPos.x, nextPos.y].Contains(right) && grid[pos.x, pos.y].Contains(left)) ||
			    (nextPos - pos == right && grid[nextPos.x, nextPos.y].Contains(left) && grid[pos.x, pos.y].Contains(right)))
			{
				int newLength = ConnectCircuitDFS(grid, limit, nextPos, pos, path.Append(nextPos));
				
				if (newLength > max) max = newLength;
				if (max == limit) return max;
			}
		}

		return max;
	}

	void StopCaching(List<Vector2Int> path)
	{
		if (path.Count == 0) return;
		
		_patchCache.TryGetValue(path[0], out List<Vector2Int> prevPath);
		if (prevPath == null)
			_patchCache.TryAdd(path[0], path);
		else if (prevPath.Count < path.Count)
			_patchCache[path[0]] = path;
	}
	
	List<List<Vector2Int>> GetValidOptions(List<Vector2Int>[,] grid, Vector2Int pos)
	{
		List<List<Vector2Int>> validDirs = new List<List<Vector2Int>>();
		
		var neighbours = Utils.GetNeighbours(grid, pos, false);
		
		// try all options
		foreach (char c in allChars)
		{
			List<Vector2Int> dirs = CharToDirs(c);

			// must not conflict with any neighbour
			bool valid = true;
			foreach (var neighbour in neighbours) {
				if (!IsValidNeighbour(neighbour, pos, grid[neighbour.x, neighbour.y], dirs)) 
					valid = false;
			}
			if (pos.x == 0 && dirs.Contains(up)) valid = false;
			if (pos.x == grid.GetLength(0)-1 && dirs.Contains(down)) valid = false;
			if (pos.y == 0 && dirs.Contains(left)) valid = false;
			if (pos.y == grid.GetLength(1)-1 && dirs.Contains(right)) valid = false;
			if (valid) validDirs.Add(dirs);
		}

		return validDirs;
	}
	
	List<Vector2Int>[,] ToDirectionalGrid(char[,] grid)
	{
		List<Vector2Int>[,] dirGrid = new List<Vector2Int>[grid.GetLength(0), grid.GetLength(1)];

		for (int i = 0; i < grid.GetLength(0); i++) {
			for (int j = 0; j < grid.GetLength(1); j++) {
				dirGrid[i, j] = CharToDirs(grid[i, j]);
			}
		}

		return dirGrid;
	}
	
	char[,] ToCharGrid(List<Vector2Int>[,] grid)
	{
		char[,] charGrid = new char[grid.GetLength(0), grid.GetLength(1)];

		for (int i = 0; i < grid.GetLength(0); i++) {
			for (int j = 0; j < grid.GetLength(1); j++) {
				charGrid[i, j] = DirsToChar(grid[i, j]);
			}
		}

		return charGrid;
	}

	char DirsToChar(List<Vector2Int> dirs)
	{
		if (dirs.Count >= 4) return '.';
		if (dirs.Count == 0) return '#';

		if (dirs.Contains(left) && dirs.Contains(right)) return '-';
		if (dirs.Contains(left) && dirs.Contains(up)) return 'J';
		if (dirs.Contains(left) && dirs.Contains(down)) return '7';
		if (dirs.Contains(right) && dirs.Contains(up)) return 'L';
		if (dirs.Contains(right) && dirs.Contains(down)) return 'F';
		if (dirs.Contains(up) && dirs.Contains(down)) return '|';

		return '#';
	}
	

	List<Vector2Int> CharToDirs(char c)
	{
		List<Vector2Int> dirs = new List<Vector2Int>();
		switch (c)
		{
			case '.':
				dirs.Add(up); dirs.Add(down); dirs.Add(left); dirs.Add(right);
				break;
			case '-':
				dirs.Add(left); dirs.Add(right);
				break;
			case '|':
				dirs.Add(up); dirs.Add(down);
				break;
			case 'F':
				dirs.Add(down); dirs.Add(right);
				break;
			case '7':
				dirs.Add(down); dirs.Add(left);
				break;
			case 'L':
				dirs.Add(up); dirs.Add(right);
				break;
			case 'J':
				dirs.Add(up); dirs.Add(left);
				break;
		}

		return dirs;
	}
	

	void Fill(List<Vector2Int>[,] grid)
	{
		Queue<Vector2Int> queue = new Queue<Vector2Int>();

		// start with edges
		for (int i = 0; i < grid.GetLength(0); i++) {
			for (int j = 0; j < grid.GetLength(1); j++) {
				queue.Enqueue(new Vector2Int(i, j));
			}
		}

		while (queue.Count != 0)
		{
			Vector2Int pos = queue.Dequeue();

			if (grid[pos.x, pos.y].Count != 4) // .
			{
				Utils.GetNeighbours(grid, pos).Where(n => grid[n.x, n.y].Count == 4).ToList().ForEach(n => queue.Enqueue(n));
				continue;
			}

			List<Vector2Int> neighbours = Utils.GetNeighbours(grid, pos).Where(n => IsValidTrace(pos, n, grid[n.x, n.y]) && grid[n.x, n.y].Count < 4).ToList(); // with damaged traces first
			if (neighbours.Count != 2) 
				neighbours = Utils.GetNeighbours(grid, pos).Where(n => IsValidTrace(pos, n, grid[n.x, n.y])).ToList();
			if (neighbours.Count != 2) continue;

			if (neighbours.Contains(pos + left)) // left
			{
				if (neighbours.Contains(pos + up)) // up
					grid[pos.x, pos.y] = CharToDirs('J');
				if (neighbours.Contains(pos + down)) // down
					grid[pos.x, pos.y] = CharToDirs('7');
				if (neighbours.Contains(pos + right)) 
					grid[pos.x, pos.y] = CharToDirs('-');
			}
			else if (neighbours.Contains(pos + right)) // right
			{
				if (neighbours.Contains(pos + up)) // up
					grid[pos.x, pos.y] = CharToDirs('L');
				if (neighbours.Contains(pos + down)) // down
					grid[pos.x, pos.y] = CharToDirs('F');
			}
			else if (neighbours.Contains(pos + down) && neighbours.Contains(pos + up))
				grid[pos.x, pos.y] = CharToDirs('|');
			
			// add . neighbours to queue
			Utils.GetNeighbours(grid, pos).Where(n => grid[n.x, n.y].Count == 4).ToList().ForEach(n => queue.Enqueue(n));
		}
	}

	long CalcPrintTime(char[,] grid)
	{
		 /*
		   | takes 2 microseconds to print.
		   - takes 3 microseconds to print.
		   F takes 5 microseconds to print.
		   7 takes 7 microseconds to print.
		   L takes 11 microseconds to print.
		   J takes 13 microseconds to print.
		 */
		long printTime = 0;
		for (int i = 0; i < grid.GetLength(0); i++) {
			for (int j = 0; j < grid.GetLength(1); j++)
			{
				if (grid[i, j] == '.' || grid[i, j] == '#') continue;
				
				int factor = 1 + i + 1000 * j;
				switch (grid[i, j])
				{
					case '|':
						factor *= 2; break;
					case '-':
						factor *= 3; break;
					case 'F':
						factor *= 5; break;
					case '7':
						factor *= 7; break;
					case 'L':
						factor *= 11; break;
					case 'J':
						factor *= 13; break;
				}
				printTime += factor;
			}
		}
		return printTime;
	}

	/*
	  F connects to the tile below it and the tile to the right.
	  7 connects to the tile below it and the tile to the left.
	  L connects to the tile above it and the tile to the right.
	  J connects to the tile above it and the tile to the left.
	    */
	bool IsValidTrace(Vector2Int pos, Vector2Int targetPos, List<Vector2Int> targetTraceDirs)
	{
		if (targetTraceDirs.Count == 4) return true;  // .
		if (targetTraceDirs.Count == 0) return false; // #
		
		if (pos.x == targetPos.x) // horizontal
		{
			if (targetTraceDirs.Contains(left) && targetTraceDirs.Contains(right)) return true;
			// if (pos.y < targetPos.y && (targetTrace == '7' || targetTrace == 'J')) return true; 
			if (pos.y < targetPos.y && targetTraceDirs.Contains(left)) return true; 
			if (pos.y > targetPos.y && targetTraceDirs.Contains(right)) return true; 
		}
		if (pos.y == targetPos.y) // vertical
		{
			if (targetTraceDirs.Contains(up) && targetTraceDirs.Contains(down)) return true;
			if (pos.x < targetPos.x && targetTraceDirs.Contains(up)) return true; 
			if (pos.x > targetPos.x && targetTraceDirs.Contains(down)) return true; 
		}
		return false;
	}
	
	bool IsValidNeighbour(Vector2Int pos, Vector2Int targetPos, List<Vector2Int> dirs, List<Vector2Int> targetTraceDirs)
	{
		if (targetTraceDirs.Count == 0) return false;
		if (dirs.Count == 4) return true;
		
		if (pos.x == targetPos.x) // horizontal
		{
			if (pos.y > targetPos.y && targetTraceDirs.Contains(right) && !dirs.Contains(left)) return false; 
			if (pos.y < targetPos.y && targetTraceDirs.Contains(left) && !dirs.Contains(right)) return false; 
			if (pos.y < targetPos.y && dirs.Contains(right) && !targetTraceDirs.Contains(left)) return false; 
			if (pos.y > targetPos.y && dirs.Contains(left) && !targetTraceDirs.Contains(right)) return false; 
		}
		if (pos.y == targetPos.y) // vertical
		{
			if (pos.x < targetPos.x && targetTraceDirs.Contains(up) && !dirs.Contains(down)) return false; 
			if (pos.x > targetPos.x && targetTraceDirs.Contains(down) && !dirs.Contains(up)) return false;
			if (pos.x < targetPos.x && dirs.Contains(down) && !targetTraceDirs.Contains(up)) return false;
			if (pos.x > targetPos.x && dirs.Contains(up) && !targetTraceDirs.Contains(down)) return false;
		}
		return true;
	}
}