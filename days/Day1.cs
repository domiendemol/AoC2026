using System.Text.RegularExpressions;

namespace AoC2026;

public class Day1
{
    public (string, string) Run(List<string> lines)
    {
        // find 3 most common, multiply
        Dictionary<short, short> list = new Dictionary<short, short>();
        foreach (string line in lines)
        {
            short nr = Convert.ToInt16(line);
            if (list.ContainsKey(nr))
                list[nr]++;
            else
                list[nr] = 1;
        }

        IOrderedEnumerable<KeyValuePair<short, short>> ordered = list.OrderByDescending(x => x.Value);
        long part1 = ordered.Take(3).Aggregate(1, (total, next) => total *= next.Key);
        long part2 = ordered.TakeLast(3).Aggregate(1, (total, next) => total *= next.Key);
        
        return (part1.ToString(), part2.ToString());
    }
}