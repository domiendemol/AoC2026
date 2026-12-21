using System.Text.RegularExpressions;

namespace AoC2026;

public class Day7
{
	private Dictionary<string, string> _duplicates = new Dictionary<string, string>();

	public (string, string) Run(List<string> input)
	{
		// pre-process
		Preprocess(input);

		// parse locations
		List<Location> locations = new List<Location>();
		foreach (string line in input)
		{
			string[] parts = line.Split(" is ");

			Match match = Regex.Match(parts[1], "at ([0-9]+),([0-9]+)");
			if (match.Success) // at
			{
				locations.Add(new Location(Deduplicate(parts[0]), int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value)));
				continue;
			}
			match = Regex.Match(parts[1], "([-+][0-9]+),([-+][0-9]+) from ([A-Z]+)");
			if (match.Success) // from (+0,-0 from H)
			{
				locations.Add(new Location(Deduplicate(parts[0]), int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value), Deduplicate(match.Groups[3].Value)));
				continue;
			}
			match = Regex.Match(parts[1], "between ([A-Z]+) and ([A-Z]+)");
			if (match.Success) // between
			{
				locations.Add(new Location(Deduplicate(parts[0]), Deduplicate(match.Groups[1].Value), Deduplicate(match.Groups[2].Value)));
			}
		}

		List<string> locationIds = new List<string>();
		locationIds.AddRange(locations.Select(l => l.id));
		locations.ForEach(l => locationIds.AddRange(l.dependencies));
		locationIds = locationIds.Distinct().ToList();

		Console.WriteLine($"Unique locations: {locationIds.Count}");
		Console.WriteLine($"Input equations: {input.Count}");

		// PART 1
		Location shovel = locations.First(l => l.id == "SHOVEL");
		Solve(locations, new List<Location>()
		{
			shovel
		});


		// PART 2

		// HashSet<Location> xUnsolvables = Solve(locations, locations.Where(l => l.id == "X").ToList());
		Location x = locations.First(l => l.id == "X");


		/*
		foreach (Location loc in locations.ToList()) // add locations without definition
		{
			if (loc.dependencies.Count >= 1 && locations.Find(l => l.id == loc.dependencies[0]) == null)
				locations.Add(new Location(loc.dependencies[0]));
			if (loc.dependencies.Count >= 2 && locations.Find(l => l.id == loc.dependencies[1]) == null)
				locations.Add(new Location(loc.dependencies[1]));
		}*/




		List<Location> xLocVars = new List<Location>();
		HashSet<string> xLocIds = new HashSet<string>();
		HashSet<string> knownLocIds = new HashSet<string>(); // locations.Where(l=>l.known).Select(l=>l.id).Distinct().ToHashSet();
		FindLocationVarsDFS(locations, x, xLocVars, knownLocIds, xLocIds);

		// add known location definitions
		xLocVars.AddRange(locations.Where(l => knownLocIds.Contains(l.id) && l.known));
		xLocVars = xLocVars.Distinct().ToList();
		Console.WriteLine($"Unique equations for X: {xLocVars.Count}");
		xLocIds = xLocVars.SelectMany(l => l.ALl()).Distinct().ToHashSet();
		Console.WriteLine($"Unique locations for X: {xLocIds.Count}");


		// remove locations that use a location only once
		Console.WriteLine($"-- Removing single location equations --");
		var singleVars = xLocVars.SelectMany(l => l.ALl()).GroupBy(l => l).Where(g => g.Count() == 1).Select(g => g.Key).Where(id => id != "X");
		Console.WriteLine(string.Join(',', singleVars));
		// now remove 
		xLocVars.RemoveAll(l => l.ALl().Any(lo => singleVars.Contains(lo)));
		xLocIds = xLocVars.SelectMany(l => l.ALl()).Distinct().ToHashSet();
		Console.WriteLine($"Unique trimmed equations for X: {xLocVars.Count}");
		Console.WriteLine($"Unique trimmed locations for X: {xLocIds.Count}");

		Dictionary<string, int> mapping = xLocIds.Select((l, indx) => new
		{
			l,
			indx
		}).ToDictionary(t => t.l, t => t.indx);

		// build equations
		// List<float[]> equations = Schmolve(locations, xLocVars, x);
		List<float[]> equations = GetEquations(mapping, xLocVars, x);
		Console.WriteLine($"Unique built equations for X: {equations.Count}");


		double[,] matrix = new double[equations.Count, mapping.Count + 1];
		for (int i = 0; i < equations.Count; i++)
		{
			for (int j = 0; j < mapping.Count; j++)
			{
				matrix[i, j] = equations[i][j];
				// Console.Write(matrix[i, j]);
			}
			// Console.WriteLine();
		}
		Console.WriteLine($"Matrix: {matrix.GetLength(0)+1},{matrix.GetLength(1)-1}");

		/*
		// the trick!
		// create equations out of columns, that have 0 for all but X (1)
		double[,] trickMatrix = Utils.RotateBy90(matrix);
		
		
		
		GaussianEliminationSolver solver = new GaussianEliminationSolver(matrix);
		double[] result = solver.SolveSystem(true);
		
		// print result
		foreach (double v in result) Console.Write($"{v} ");
		Console.WriteLine();
		
		Console.WriteLine($"Result: {result[mapping["X"]]}");
		*/
		
		
		return ($"{shovel.pos.x},{shovel.pos.y}", $"{x.pos.x},{x.pos.y}");
	}

	void Preprocess(List<string> input)
	{
		_duplicates = input
			.Where(l => l.Contains(" from "))
			.Select(l => l.Split(" is ", 2))
			.GroupBy(parts => parts[1], parts => parts[0])
			.Where(g => g.Count() > 1)
			.Select(g => g.ToList())
			.ToDictionary(items => items[0], items => items[1]);
		
		var betweenDuplicates = input
			.Where(l => l.Contains(" between "))
			.Select(l => l.Split(" is ", 2))
			.GroupBy(parts => parts[1], parts => parts[0])
			.Where(g => g.Count() > 1)
			.Select(g => g.ToList())
			.ToDictionary(items => items[0], items => items[1]);
		foreach (string s in betweenDuplicates.Keys)
		{
			if (!_duplicates.TryAdd(s, betweenDuplicates[s]))
			{
				if (betweenDuplicates[s] !=_duplicates[s])
				{
					_duplicates.Add(_duplicates[s], betweenDuplicates[s]);
					_duplicates[s] =  betweenDuplicates[s];
				}
			}
		}
	}
	
	string Deduplicate(string location)
	{
		string final;
		if (!_duplicates.TryGetValue(location, out final))
			final = location;
		else 
			final = Deduplicate(final);
		return final;
	}
	
	void Solve(List<Location> locations, List<Location> locationsToSolve)
	{
		// start from SHOVEL
		// follow dependencies down and try to solve
		// store dependencies in set, remove when dependency is solved/known
		// keep going until all solved/known

		HashSet<string> uniqueLocationIds = new HashSet<string>();
		
		LinkedList<Location> queue = new LinkedList<Location>();
		locationsToSolve.ForEach(l => queue.AddLast(l));
		
		while (queue.Count != 0)
		{
			Location loc = queue.First();
			queue.RemoveFirst();
			
			uniqueLocationIds.Add(loc.id);
			loc.dependencies.ForEach(d => uniqueLocationIds.Add(d));
			
			if (loc.tries++ > 1000) continue;
		
			// try solve
			if (loc.dependencies.Count == 1)
			{
				Location dep = locations.Find(l => l.id == loc.dependencies[0]);
				if (dep == null)
				{
					dep = new Location(loc.dependencies[0], -loc.offset.x, -loc.offset.y, loc.id);
					locations.Add(dep);
				}
				if (dep.known)
				{
					loc.pos = dep.pos + loc.offset;
					loc.known = true;
				}
				else if (!queue.Contains(dep)) queue.AddFirst(dep);
				
			}
			else if (loc.dependencies.Count == 2)
			{
				Location dep1 = locations.Find(l => l.id == loc.dependencies[0]);
				Location dep2 = locations.Find(l => l.id == loc.dependencies[1]);
				if (dep1 != null && dep2 != null && dep1.known && dep2.known)
				{
					loc.pos = (dep1.pos + dep2.pos) / 2;
					loc.known = true;
				}
				else
				{
					// TODO CREATE location
					if (dep1 == null)
					{
						dep1 = new Location(loc.dependencies[0], loc.id, loc.dependencies[1]);
						locations.Add(dep1);
						queue.AddFirst(dep1);
					}
					if (dep2 == null)
					{
						dep2 = new Location(loc.dependencies[1], loc.id, loc.dependencies[0]);
						locations.Add(dep2);
						queue.AddFirst(dep2);
					}

					if (dep1 != null && !dep1.known && !queue.Contains(dep1)) queue.AddFirst(dep1);
					if (dep2 != null && !dep2.known && !queue.Contains(dep2)) queue.AddFirst(dep2);
				}
			}

			if (!loc.known)
			{
				queue.AddLast(loc);
			}
		}
		
		Console.WriteLine($"Unique locations for SHOVEL: {uniqueLocationIds.Count}");
	}
	
	
	List<string> FindLocationVars(List<Location> locations, Location start)
	{
		List<string> locationVars = [];
		
		LinkedList<Location> queue = new LinkedList<Location>();
		queue.AddLast(start);
		
		while (queue.Count != 0)
		{
			Location loc = queue.First();
			queue.RemoveFirst();
			if (loc == null) continue;
			if (loc.scanned) continue;
			
			locationVars.Add(loc.id);
			if (loc.dependencies.Count >= 1) locationVars.Add(loc.dependencies[0]);
			if (loc.dependencies.Count >= 2) locationVars.Add(loc.dependencies[1]);
			
			List<string> ids = new List<string>(){loc.id};
			ids.AddRange(loc.dependencies);

			// find all location definitions where location or dependencies are part of
			IEnumerable<Location> newLocs = locations.Where(l => ids.Contains(l.id) || ids.Contains(l.dependencies.TryGetValue(0)) || ids.Contains(l.dependencies.TryGetValue(1)));

			foreach (Location newLoc in newLocs)
			{
				if (newLoc.scanned) continue;
				
				queue.AddLast(newLoc);
				locationVars.Add(newLoc.id);
				
				if (newLoc.dependencies.Count >= 1)
				{
					Location dep1Loc = locations.Find(l => l.id == newLoc.dependencies[0]);
					if (dep1Loc != null && !dep1Loc.scanned) queue.AddLast(dep1Loc);
				}
				if (newLoc.dependencies.Count >= 2)
				{
					Location dep1Loc = locations.Find(l => l.id == newLoc.dependencies[1]);
					if (dep1Loc != null && !dep1Loc.scanned) queue.AddLast(dep1Loc);
				}
			}
			
			loc.scanned = true;
		}
		
		return locationVars.Distinct().ToList();
	}
	
	// TODO DFS will be better here because it's hard to keep track
	// DFS until we find known var
	void FindLocationVarsDFS(List<Location> locations, Location loc, List<Location> locEquations, HashSet<string> knowns, HashSet<string> locIds)
	{
		if (loc.scanned) return;
		
		locIds.Add(loc.id);
		loc.scanned = true;
		
		// ah, we know coords. Stop going deeper for this location
		if (loc.known)
		{
			knowns.Add(loc.id);
			if (loc.dependencies.Count(id => locIds.Contains(id)) == 0)
				return;
		}
	
		locEquations.Add(loc);

		
		List<string> ids = new List<string>(){loc.id};
		ids.AddRange(loc.dependencies);
		// locIds.AddRange(loc.dependencies);
		//ids = ids.Where(id => !knowns.Contains(id)).ToList();

		// find all location definitions where location or dependencies are part of
		IEnumerable<Location> newLocs = locations.Where(l => ids.Contains(l.id) || ids.Contains(l.dependencies.TryGetValue(0)) || ids.Contains(l.dependencies.TryGetValue(1)));

		foreach (Location newLoc in newLocs)
		{
			if (newLoc.scanned) continue;
			//if (knowns.Contains(newLoc.id)) continue;
			
			// only go deeper if
			// - at least one location in locEquations 
			// -  
			//if (!knowns.Contains(newLoc.id))
			{
				locIds.Add(newLoc.id);
				FindLocationVarsDFS(locations, newLoc, locEquations, knowns, locIds);
			}
			
			/*
			if (newLoc.dependencies.Count >= 1)
			{
				Location dep1Loc = locations.Find(l => l.id == newLoc.dependencies[0]);
				if (dep1Loc != null && !dep1Loc.scanned && !knowns.Contains(dep1Loc.id)) 			
					FindLocationVarsDFS(locations, dep1Loc, locEquations, knowns);

			}
			if (newLoc.dependencies.Count >= 2)
			{
				Location dep1Loc = locations.Find(l => l.id == newLoc.dependencies[1]);
				if (dep1Loc != null && !dep1Loc.scanned && !knowns.Contains(dep1Loc.id)) 
					FindLocationVarsDFS(locations, dep1Loc, locEquations, knowns);
			}
			*/
		}
		
		return;
	}
	
	List<float[]> GetEquations(Dictionary<string, int> mapping, List<Location> locationVars, Location start)
	{
		List<float[]> equations = new();
		
		LinkedList<Location> queue = new LinkedList<Location>();
		queue.AddLast(start);

		foreach (Location loc in locationVars)
		{
			if (!mapping.ContainsKey(loc.id) && !mapping.ContainsKey(loc.dependencies.TryGetValue(0, "")) && !mapping.ContainsKey(loc.dependencies.TryGetValue(1, "")))
				continue;
			if (loc.dependencies.Count == 0 && loc.pos.x == 0 && loc.pos.y == 0) continue; // TODO
			
			float[] eq1 = new float[mapping.Count+1];
			float[] eq2 = new float[mapping.Count+1];
			eq1[mapping[loc.id]] = 1;

			if (loc.dependencies.Count == 0)
			{
				eq1[^1] = loc.pos.x;
				eq2[^1] = loc.pos.y;
			}
			else if (loc.dependencies.Count == 1)
			{
				// A = B + offset
				eq1[mapping[loc.dependencies[0]]] = -1f;
				eq2[mapping[loc.dependencies[0]]] = -1f;
				eq1[^1] = loc.offset.x;
				eq2[^1] = loc.offset.y;
			}
			else if (loc.dependencies.Count == 2)
			{
				eq1[mapping[loc.dependencies[0]]] = -1/2f;
				eq2[mapping[loc.dependencies[1]]] = -1/2f;
			}
			
			equations.Add(eq1);
			// equations.Add(eq2);
		}
		
		
		foreach (string key in _duplicates.Keys)
		{
			if (!mapping.ContainsKey(key)) continue;
			float[] eq1 = new float[locationVars.Count+1];
			eq1[mapping[key]] = 1;
			eq1[mapping[_duplicates[key]]] = -1;
			equations.Add(eq1);
		}
		
		
		return equations;
	}
	
	class Location
	{
		public string id;
		public Vector2Int pos;
		public bool known = false;
		public bool scanned = false;

		public Vector2Int offset;
		public List<string> dependencies = new List<string>();
		
		public int tries = 0;

		public Location(string id, int x, int y)
		{
			this.id = id;
			pos.x = x;
			pos.y = y;
			known = true;
		}

		public Location(string id)
		{
			this.id = id;
		}

		public Location(string id, int offsetX, int offsetY, string fromLocation)
		{
			this.id = id;
			offset.x = offsetX;
			offset.y = offsetY;
			dependencies.Add(fromLocation);
		}

		public Location(string id, string betweenLoc1, string betweenLoc2)
		{
			this.id = id;
			dependencies.Add(betweenLoc1);
			dependencies.Add(betweenLoc2);
		}

		public IEnumerable<string> ALl()
		{
			return dependencies.Union(new List<string>(){id});
		}
	}
}