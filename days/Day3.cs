using System.Text.RegularExpressions;

namespace AoC2026;

public class Day3
{

	public (string, string) Run(List<string> lines)
	{
		char[,] grid = Utils.ToCharArray(lines);

		// find nr of squares starting from every #
		int part1 = 0;
		for (int i = 0; i < grid.GetLength(0) - 1; i++)
		{
			for (int j = 0; j < grid.GetLength(1) - 1; j++)
			{
				if (grid[i, j] == '#')
					part1 += FindProperSquares(i, j, grid);
			}
		}

		int part2 = 0;
		for (int i = 0; i < grid.GetLength(0); i++)
		{
			for (int j = 0; j < grid.GetLength(1); j++)
			{
				if (grid[i, j] == '#')
					part2 += FindSquares(i, j, grid);
			}
		}

		return (part1.ToString(), part2.ToString());
	}
	
	// second version: try all rotated squares
	int FindSquares(int row, int col, char[,] grid)
	{
		int limit = Math.Min(row, col)+1;
		int result = 0;
		for (int i = 0; i < Math.Min(grid.GetLength(0)-limit, grid.GetLength(1)-limit); i++)
		{
			if (row + i >= grid.GetLength(0)) break;
			
			for (int j = 1; j < Math.Min(grid.GetLength(0)-limit, grid.GetLength(1)-limit); j++)
			{
				if (col + j >= grid.GetLength(1)) break;
				if (row + i + j >= grid.GetLength(0)) break;
				
				if (grid.TryGetValue(row + i, col + j) == '#' && 
				    grid.TryGetValue(row + i + j, col + j - i ) == '#' && 
				    grid.TryGetValue(row + i + j - i, col + j - i - j) == '#')
				{
					result++;
				}
			}
		}

		return result;
	}

	// first version: assume straight square
	int FindProperSquares(int row, int col, char[,] grid)
	{
		int result = 0;
		for (int i = 1; i < Math.Min(grid.GetLength(0)-row, grid.GetLength(1)-col); i++)
		{
			if (grid[row + i, col] == '#' && grid[row, col + i] == '#' && grid[row + i, col + i] == '#')
			{
				result++;
			}
		}

		return result;
	}
}