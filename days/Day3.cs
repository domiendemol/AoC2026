using System.Text.RegularExpressions;

namespace AoC2026;

public class Day3
{
	struct Square
	{
		public int row;
		public int col;
		public int size;
	}

	public (string, string) Run(List<string> lines)
	{
		char[,] grid = Utils.ToCharArray(lines);

		List<Square> squares = new List<Square>();
		for (int i = 0; i < grid.GetLength(0) - 1; i++)
		{
			for (int j = 0; j < grid.GetLength(1) - 1; j++)
			{
				if (grid[i, j] == '#')
				{
					// check if square
					List<int> squareSizes = FindProperSquares(i, j, grid);
					if (squareSizes != null)
					{
						foreach (int squareSize in squareSizes)
						{
							squares.Add(new Square(){row = i, col = j, size = squareSize});
						}
					}
				}
			}
		}
		int part1 = squares.Count;
		
		squares = new List<Square>();
		for (int i = 0; i < grid.GetLength(0); i++)
		{
			for (int j = 0; j < grid.GetLength(1); j++)
			{
				if (grid[i, j] == '#')
				{
					// check if square
					List<int> squareSizes = FindSquares(i, j, grid);
					if (squareSizes != null)
					{
						foreach (int squareSize in squareSizes)
						{
							squares.Add(new Square(){row = i, col = j, size = squareSize});
						}
					}
				}
			}
		}
		int part2 = squares.Count;

		return (part1.ToString(), part2.ToString());
	}
	
	List<int> FindSquares(int row, int col, char[,] grid)
	{
		List<int> squareSizes = null;
		for (int i = 0; i < Math.Max(grid.GetLength(0), grid.GetLength(1)); i++)
		{
			for (int j = 1; j < Math.Max(grid.GetLength(0), grid.GetLength(1)); j++)
			{
				if (grid.TryGetValue(row + i, col + j) == '#' && grid.TryGetValue(row + i + j, col + j - i )== '#' && grid.TryGetValue(row + i + j - i, col + j - i - j) == '#')
				{
					if (squareSizes == null) squareSizes = new List<int>();
					squareSizes.Add(i);
				}
			}
		}

		return squareSizes;
	}

	List<int> FindProperSquares(int row, int col, char[,] grid)
	{
		List<int> squareSizes = null;
		for (int i = 1; i < Math.Min(grid.GetLength(0)-row, grid.GetLength(1)-col); i++)
		{
			if (grid[row + i, col] == '#' && grid[row, col + i] == '#' && grid[row + i, col + i] == '#')
			{
				if (squareSizes == null) squareSizes = new List<int>();
				squareSizes.Add(i);
			}
		}

		return squareSizes;
	}
}