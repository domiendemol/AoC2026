namespace AoC2026;


	// 
// Represents a system of linear equations that can be solved using Gaussian elimination.
// The class provides methods to solve the system and print the steps in detail.
// 
public class GaussianEliminationSolver
{
	private double[,] matrix;
	private int rowCount;
	private int columnCount;
        
	public double[,] Matrix => matrix;
        
	// <summary>
	// Constructs a new GaussianEliminationSolver with the provided matrix.
	//
	// Parameters:
	// - inputMatrix: The matrix representing the system of linear equations.
	// </summary>
	public GaussianEliminationSolver(double[,] inputMatrix)
	{
		matrix = inputMatrix;
		rowCount = matrix.GetLength(0);
		columnCount = matrix.GetLength(1);
	}
    
	// <summary>
	// Solves the system of linear equations using Gaussian elimination.
	//
	// Returns:
	// - An array of doubles representing the solution to the system of equations.
	// </summary>
	public double[] SolveSystem(bool reduceFully = true)
	{
		// Perform Gaussian elimination.
		for (int pivotRow = 0; pivotRow < columnCount-1 && pivotRow < rowCount; pivotRow++) // rowCount -> columnCount - 1
		{
			// Find the pivot element.
			int pivotColumn = pivotRow;
			double pivotElement = matrix[pivotRow, pivotColumn];

			// check for zero coefficients
			if (Math.Abs(pivotElement) < 0.00001)
			{
				// find non-zero coefficient
				int swapRow = pivotColumn + 1;
				for (; swapRow < rowCount; swapRow++)
					if (matrix[swapRow, pivotColumn] != 0)
						break;
	            
				if (swapRow < rowCount && (matrix[swapRow, pivotColumn] != 0)) // found a non-zero coefficient?
				{
					// yes, then swap it with the above
					// Console.WriteLine($"non zero: {pivotColumn}, swapping row {pivotRow} with {swapRow}");
					double[] tmp = new double[columnCount];
					for (int i = 0; i < columnCount; i++)
					{
						tmp[i] = matrix[swapRow, i];
						matrix[swapRow, i] = matrix[pivotColumn, i];
						matrix[pivotColumn, i] = tmp[i];
					}
				}
			}
            
			pivotElement = matrix[pivotRow, pivotColumn];
			if (pivotColumn >= columnCount) continue;
			if (pivotRow >= rowCount) continue;
			if (Math.Abs(pivotElement) < 0.00001) continue;
            
			// Scale/normalize the pivot row.
			for (int j = pivotColumn; j < columnCount; j++)
			{
				matrix[pivotRow, j] /= pivotElement;
			}

			// Eliminate other rows.
			for (int i = reduceFully ? 0 : pivotRow+1; i < rowCount; i++)
			{
				if (i == pivotRow) continue;
				double factor = matrix[i, pivotColumn];
				if (i >= columnCount-1 && pivotRow == i-1) continue; // CHANGED 2025-12-18
				// if (factor == 0) continue;

				for (int j = pivotColumn; j < columnCount; j++)
				{
					matrix[i, j] -= factor * matrix[pivotRow, j];
				}
			}
		}

		// Back substitution to find the solution.
		double[] solution = new double[columnCount-1];
		// last solution value is bottom right matrix val
		int lastVarRow = Math.Min(rowCount - 1, solution.Length - 1);
		solution[lastVarRow] = matrix[rowCount - 1, columnCount - 1];

		// for (int i = rowCount - 2; i >= 0; i--)
		for (int i = solution.Length-1; i >= 0; i--)
		{
			// if (i >= matrix.GetLength(0)) continue;
			
			double sum = 0;
			for (int j = i + 1; j < columnCount - 1; j++)
			{
				sum += matrix[i, j] * solution[j];
			}

			solution[i] = (double)Math.Round((Decimal) (matrix[i, columnCount - 1] - sum), 3);
		}

		return solution;
	}

	// <summary>
	// Prints the steps of Gaussian elimination in detail.
	// </summary>
	public void PrintSteps(bool reduceFully = true)
	{
		Console.WriteLine("Gaussian Elimination Steps:");

		for (int pivotRow = 0; pivotRow < columnCount-1; pivotRow++) // CHANGED 2025-12-18 rowCount -> columnCount - 1
		{
			Console.WriteLine($"Step {pivotRow + 1}:");

			// Print the current matrix.
			for (int i = 0; i < rowCount; i++)
			{
				for (int j = 0; j < columnCount; j++)
				{
					Console.Write($"{matrix[i, j],-5}");
				}

				Console.WriteLine();
			}

			Console.WriteLine();

			int pivotColumn = pivotRow;
			if (pivotColumn >= columnCount) continue;
			if (pivotRow >= rowCount) continue;
			// Find the pivot element.
			double pivotElement = matrix[pivotRow, pivotColumn];
            

			// check for zero coefficients
			if (Math.Abs(pivotElement) < 0.00001)
			{
				// find non-zero coefficient
				int swapRow = pivotColumn + 1;
				for (; swapRow < rowCount; swapRow++)
					if (Math.Abs(matrix[swapRow, pivotColumn]) > 0.00001)
						break;
	            
				if (swapRow < rowCount && (matrix[swapRow, pivotColumn] != 0)) // found a non-zero coefficient?
				{
					Console.WriteLine($"non zero: {pivotColumn}, swapping with {swapRow}");
						
					// yes, then swap it with the above
					double[] tmp = new double[columnCount];
					for (int i = 0; i < columnCount; i++)
					{
						tmp[i] = matrix[swapRow, i];
						matrix[swapRow, i] = matrix[pivotColumn, i];
						matrix[pivotColumn, i] = tmp[i];
					}
				}
			}
            
			pivotElement = matrix[pivotRow, pivotColumn];
			if (Math.Abs(pivotElement) < 0.00001) continue;

			// Scale the pivot row.
			for (int j = pivotColumn; j < columnCount; j++)
			{
				matrix[pivotRow, j] /= pivotElement;
			}
            
			// Eliminate other rows.
			for (int i = reduceFully ? 0 : pivotRow + 1; i < rowCount; i++)
			{
				if (i == pivotRow) continue;
				if (i >= columnCount-1 && pivotRow == i-1) continue; // CHANGED 2025-12-18
				double factor = matrix[i, pivotColumn];
				//if (matrix[i, i] != 0 && (matrix[i, i] - factor * matrix[pivotRow, i]) == 0) continue;

				for (int j = pivotColumn; j < columnCount; j++)
				{
					matrix[i, j] -= factor * matrix[pivotRow, j];
				}
			}
		}

		// Print the current matrix.
		Console.WriteLine($"Result:");
		for (int i = 0; i < rowCount; i++)
		{
			for (int j = 0; j < columnCount; j++)
			{
				Console.Write($"{matrix[i, j],-5}");
			}

			Console.WriteLine();
		}
        
		Console.WriteLine("Gaussian Elimination Completed.");
	}
}