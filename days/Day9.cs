namespace AoC2026;

public class Day9
{
	public (string, string) Run(List<string> input)
	{
		char[,] grid = Utils.ToCharArray(input);
		
		// loop over damaged traces
		// start with edges, but add all other 
		// use queue
		// try assign traces
		// add adjacent damaged traces to the back? or front?
		
		// PART 1
		Fill(grid);
		long part1 = CalcPrintTime(grid);
		
		Utils.PrintCharArray(grid);
		
		
		// PART 2
		// TODO DFS
		// follow path, keep circuit length
		// try making it longer and longer until stuck, then backtrack
		
		return (part1.ToString(), "");
	}

	void Fill(char[,] grid)
	{
		Queue<Vector2Int> queue = new Queue<Vector2Int>();

		for (int i = 0; i < grid.GetLength(0); i++)
		{
			for (int j = 0; j < grid.GetLength(1); j++)
			{
				queue.Enqueue(new Vector2Int(i, j));
			}
		}

		while (queue.Count != 0)
		{
			Vector2Int pos = queue.Dequeue();

			if (grid[pos.x, pos.y] != '.')
			{
				Utils.GetNeighbours(grid, pos).Where(n => grid[n.x, n.y] == '.').ToList().ForEach(n => queue.Enqueue(n));
				continue;
			}

			List<Vector2Int> neighbours = Utils.GetNeighbours(grid, pos).Where(n => IsValidTrace(pos, n, grid[n.x, n.y]) && grid[n.x, n.y] != '.').ToList(); // with damaged traces first
			if (neighbours.Count != 2) 
				neighbours = Utils.GetNeighbours(grid, pos).Where(n => IsValidTrace(pos, n, grid[n.x, n.y])).ToList();
			if (neighbours.Count != 2) continue;

			if (neighbours.Contains(pos - new Vector2Int(0, 1))) // left
			{
				if (neighbours.Contains(pos - new Vector2Int(1, 0))) // up
					grid[pos.x, pos.y] = 'J';
				if (neighbours.Contains(pos + new Vector2Int(1, 0))) // down
					grid[pos.x, pos.y] = '7';
				if (neighbours.Contains(pos + new Vector2Int(0, 1))) 
					grid[pos.x, pos.y] = '-';
			}
			else if (neighbours.Contains(pos + new Vector2Int(0, 1))) // right
			{
				if (neighbours.Contains(pos - new Vector2Int(1, 0))) // up
					grid[pos.x, pos.y] = 'L';
				if (neighbours.Contains(pos + new Vector2Int(1, 0))) // down
					grid[pos.x, pos.y] = 'F';
			}
			else if (neighbours.Contains(pos + new Vector2Int(1, 0)) && neighbours.Contains(pos - new Vector2Int(1, 0)))
				grid[pos.x, pos.y] = '|';
			
			Utils.GetNeighbours(grid, pos).Where(n => grid[n.x, n.y] == '.').ToList().ForEach(n => queue.Enqueue(n));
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
		for (int i = 0; i < grid.GetLength(0); i++)
		{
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
	bool IsValidTrace(Vector2Int pos, Vector2Int targetPos, char targetTrace)
	{
		if (targetTrace == '.') return true;
		if (targetTrace == '#') return false;
		
		if (pos.x == targetPos.x) // horizontal
		{
			if (targetTrace == '-') return true;
			if (pos.y < targetPos.y && (targetTrace == '7' || targetTrace == 'J')) return true; 
			if (pos.y > targetPos.y && (targetTrace == 'F' || targetTrace == 'L')) return true; 
		}
		if (pos.y == targetPos.y) // vertical
		{
			if (targetTrace == '|') return true;
			if (pos.x < targetPos.x && (targetTrace == 'L' || targetTrace == 'J')) return true; 
			if (pos.x > targetPos.x && (targetTrace == 'F' || targetTrace == '7')) return true; 
		}
		return false;
	}
}