namespace AoC2026;

public class Day6
{
    Dictionary<int, HashSet<int>> _lights = new Dictionary<int, HashSet<int>>();
    private List<int> _corners = null;
    private List<int> _edges = null;

    public (string, string) Run(List<string> lines)
    {
        int part1 = 0;
        string part2 = "";

        // parse to dictionary light->connected lights
        foreach (var line in lines)
        {
            int first = int.Parse(line.Substring(0, line.IndexOf('-')));
            _lights.TryAdd(first, new HashSet<int>());
            foreach (string conn in line.Substring(line.IndexOf('-') + 1).Split(','))
            {
                _lights.TryAdd(int.Parse(conn), new HashSet<int>());
                _lights[first].Add(int.Parse(conn));
                _lights[int.Parse(conn)].Add(first);
            }
        }
        
        // construct grid
        _corners = _lights.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).Distinct().ToList();
        _edges = _lights.Where(kvp => kvp.Value.Count == 3).Select(kvp => kvp.Key).Distinct().ToList();
        int gridSize = (int)Math.Sqrt(_lights.Count);
        int[,] grid = new int[gridSize, gridSize];
        
        // first construct edges based on lights with 2 (corners) and 3 (edge lights)
        ConstructEdges(grid);
        
        // then fill in all 'center' lights, by finding matching lights in already defined neighbours in grid
        List<int> visited = new List<int>();
        for (int i = 1; i < gridSize-1; i++)
        {
            for (int j = 1; j < gridSize-1; j++)
            {
                // take neighbours from grid, extract light id from it
                int light = _lights.Where(e => e.Key == grid[i, j + 1] || e.Key == grid[i + 1, j] || e.Key == grid[i - 1, j] || e.Key == grid[i, j - 1])
                    .SelectMany(e => e.Value).ToList()
                    .Where(v => !_corners.Contains(v))
                    .Where(v => !_edges.Contains(v))
                    .Where(v => !visited.Contains(v))                    
                    .GroupBy(q => q)
                    .OrderByDescending(gp => gp.Count())
                    .First().Key;
                
                grid[i, j] = light;
                visited.Add(light);
            }
        }
        part1 = grid[gridSize/2, gridSize/2];

        
        // PART 2
        // The light with ID 1 goes at coordinates 47,30.
        // The light with ID 2 goes at coordinates 29,59.
        // The light with ID 3 goes at coordinates 56,35.
        //  -> dist between 1 and 2 == 18,-29
        for (int i = 0; i < 100; i++)
        {
            grid = Utils.RotateBy90(grid);
            
            Vector2Int pos1 = Utils.FindIndex(grid, 1);
            Vector2Int pos2 = Utils.FindIndex(grid, 2);

            if (pos1 - pos2 == new Vector2Int(18, -29))
            {
                // right orientation found, now just shift to match required coordinates
                int rowShift = pos1.x - 47;
                int colShift = pos1.y - 30;
                
                Vector2Int index = Utils.FindIndex(grid, 2026);
                part2 = $"{index.x - rowShift},{index.y - colShift}";
                break;
            }
            
            // try flip too
            grid = Utils.FlipHorizontally(grid);
        }
        
        return (part1.ToString(), part2);
    }

    void ConstructEdges(int[,] grid)
    {
        List<int> corners = _lights.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).Distinct().ToList();
        List<int> edges = _lights.Where(kvp => kvp.Value.Count == 3).Select(kvp => kvp.Key).Distinct().ToList();
        int gridSize = (int)Math.Sqrt(_lights.Count);
        
        grid[0, 0] = _corners[0]; // start with first corner, doesn't matter
        
        // construct first edge
        ConstructEdge(grid, (0, 0), (0, 1), edges, corners.Where(el => el != grid[0,0]).ToList());
        ConstructEdge(grid, (0, gridSize-1), (1, 0), edges, corners);
        ConstructEdge(grid, (gridSize-1, gridSize-1), (0, -1), edges, corners);
        ConstructEdge(grid, (gridSize - 1, 0), (-1, 0), edges, corners);
    }

    int ConstructEdge(int[,] grid, (int row, int col) start, (int row, int col) direction, List<int> edges, List<int> corners)
    {
        for (int i = 1; i < grid.GetLength(0) - 1; i++)
        {
            (int row, int col) currPos = (start.row + direction.row * (i-1), start.col + direction.col * (i-1));
            (int row, int col) nextPos = (start.row + direction.row * i, start.col + direction.col * i);
            grid[nextPos.row, nextPos.col] = _lights[grid[currPos.row, currPos.col]].First(l => edges.Contains(l));
            edges.Remove(grid[nextPos.row, nextPos.col]);
        }
        
        (int row, int col) curPos = (start.row + direction.row * (grid.GetLength(0) - 2), start.col + direction.col * (grid.GetLength(0) - 2)); 
        (int row, int col) lastPos = (start.row + direction.row * (grid.GetLength(0) - 1), start.col + direction.col * (grid.GetLength(0) - 1)); 
        grid[lastPos.row, lastPos.col] = _lights[grid[curPos.row, curPos.col]].First(l => corners.Contains(l));
        
        // return new found corner
        return grid[lastPos.row, lastPos.col];
    }
}