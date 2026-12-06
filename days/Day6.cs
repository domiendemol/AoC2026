namespace AoC2026;

public class Day6
{
    Dictionary<int, List<int>> _lights = new Dictionary<int, List<int>>();
    private List<int> _corners = null;
    private List<int> _edges = null;
    private List<int> _centers = null;

    public (string, string) Run(List<string> lines)
    {
        int part1 = 0;
        int part2 = 0;

        
        foreach (var line in lines)
        {
            int first = int.Parse(line.Substring(0, line.IndexOf('-')));
            _lights.TryAdd(first, new List<int>());
            foreach (string conn in line.Substring(line.IndexOf('-') + 1).Split(','))
            {
                _lights.TryAdd(int.Parse(conn), new List<int>());
                _lights[first].Add(int.Parse(conn));
            }
        }
        
        // foreach (var light in lights)
            // Console.WriteLine($"{light.Key}: {light.Value.Count}");
        
        // find middle...
        // 4 neighbours
        // going left, right, up, down should have same amount of steps to edge
        // is that all we care about? or should we actually try to map the lights to the grid

        _corners = _lights.Where(kvp => kvp.Value.Count == 2).Select(kvp => kvp.Key).ToList();
        _centers = _lights.Where(kvp => kvp.Value.Count == 3).Select(kvp => kvp.Key).ToList();
        _edges = _lights.Where(kvp => kvp.Value.Count == 4).Select(kvp => kvp.Key).ToList();
        int gridSize = (int)Math.Sqrt(_lights.Count);
        // int maxNeighbours = lights.MaxBy(l => l.Value.Count).Value.Count;
        
        int[,] grid = new int[gridSize, gridSize];
        grid[0, 0] = _corners[0];
        // construct first edge
        int cornerLight = ConstructEdge(grid, (0, 0), (0, 1));
    // TODO 3 more times
    
        // then loop over centers to try and assign them all
            
        return (part1.ToString(), part2.ToString());
    }

    int ConstructEdge(int[,] grid, (int row, int col) start, (int row, int col) direction)
    {
        for (int i = 1; i < grid.GetLength(0) - 1; i++)
        {
            (int row, int col) currPos = (start.row + direction.row * (i-1), start.col + direction.col * (i-1));
            (int row, int col) nextPos = (start.row + direction.row * i, start.col + direction.col * i);
            grid[nextPos.row, nextPos.col] = _lights[grid[currPos.row, currPos.col]].First(l => _edges.Contains(l));
            _edges.Remove(grid[currPos.row, currPos.col]);
        }
        
        (int row, int col) curPos = (start.row + direction.row * (grid.GetLength(0) - 2), start.col + direction.col * (grid.GetLength(0) - 2)); 
        (int row, int col) lastPos = (start.row + direction.row * (grid.GetLength(0) - 1), start.col + direction.col * (grid.GetLength(0) - 1)); 
        grid[lastPos.row, lastPos.col] = _lights[grid[curPos.row, curPos.col]].First(l => _corners.Contains(l));
        _corners.Remove(grid[lastPos.row, lastPos.col]);
        
        // return new found corner
        return grid[lastPos.row, lastPos.col];
    }

    struct Light
    {
        public int id;
        public List<int> lights;
    }
}