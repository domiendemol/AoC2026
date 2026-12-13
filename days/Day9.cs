namespace AoC2026;

public class Day9
{
	static Vector2Int up = new Vector2Int(-1, 0);
	static Vector2Int down = new Vector2Int(1, 0);
	static Vector2Int left = new Vector2Int(0, -1);
	static Vector2Int right = new Vector2Int(0, 1);
	static char[] allChars = {'-', 'F', 'J', '7', 'L', '|'};
	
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
		List<Vector2Int> path = new List<Vector2Int>(){};
		int maxLength = charGrid.Cast<char>().Count(c => c != '#');

		//maxLength = 6;
		int circuitLength = ConnectCircuitDFS(grid, maxLength,new Vector2Int(0, 0), new Vector2Int(0, 0), path);
		
		charGrid = ToCharGrid(grid); 
		long part2 = CalcPrintTime(charGrid);

		Utils.PrintCharArray(charGrid);

		
		return (part1.ToString(), part2.ToString());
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
		if (pos == new Vector2Int(0,0) && path.Count() > 0 && path.Count() < limit) return max-1;		
        
		//Console.WriteLine($"{path.Count()} - {pos}");
		
		var nb = Utils.GetNeighbours(grid, pos, false).Where(x => !path.Contains(x)).ToList();
		
		for (int i = 0; i < nb.Count; i++)
		{
			Vector2Int nextPos = nb[i];
			if (grid[nextPos.x, nextPos.y].Count == 0) continue; // #
			if (grid[nextPos.x, nextPos.y].Count == 4)			 // .
			{
				List<Vector2Int> origDirs = grid[nextPos.x, nextPos.y];
				var options = GetValidOptions(grid, nextPos); 
				foreach (List<Vector2Int> option in options)
				{				
					if (!IsValidTrace(pos, nextPos, option)) continue;
					
					// pick and set new char
					grid[nextPos.x, nextPos.y] = option;
					
					// Utils.PrintCharArray(ToCharGrid(grid));

					if (pos == new Vector2Int(1, 2) && nextPos == new Vector2Int(1,3))
						Console.WriteLine($"{DirsToChar(grid[pos.x, pos.y])} -> {DirsToChar(option)}: {path.Count()}");
					
					int newLength = ConnectCircuitDFS(grid, limit, nextPos, pos, path.Append(nextPos));
					
					if (pos == new Vector2Int(1, 2) && nextPos == new Vector2Int(1,3))
						Console.WriteLine($"{DirsToChar(grid[pos.x, pos.y])} -> {DirsToChar(option)}: -> {newLength}");
					
					if (newLength > max) max = newLength;
					if (max == limit) return max;
					
					// revert
					grid[nextPos.x, nextPos.y] = origDirs;
				}
			}

			else if ((nextPos - pos == down && grid[nextPos.x, nextPos.y].Contains(up) && grid[pos.x, pos.y].Contains(down)) ||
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

	List<List<Vector2Int>> GetValidOptions(List<Vector2Int>[,] grid, Vector2Int pos)
	{
		List<List<Vector2Int>> validDirs = new List<List<Vector2Int>>();
		
		var neighbours = Utils.GetNeighbours(grid, pos, false);
		
		// try all options
		for (int i = 0; i < allChars.Length; i++)
		{
			// try char
			char c = allChars[i];
			List<Vector2Int> dirs = CharToDirs(c);

			// must not conflict with any neighbour
			bool valid = true;
			foreach (var neighbour in neighbours)
			{
				if (!IsValidNeighbour(neighbour, pos, grid[neighbour.x, neighbour.y], dirs)) 
					valid = false;
			}
			if (valid)
				validDirs.Add(dirs);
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