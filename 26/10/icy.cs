using System.Diagnostics;

Debug.Assert(ShortestPath("test.txt") == 48384);
Console.WriteLine($"Part One: {ShortestPath("today.txt")}");

Debug.Assert(ShortestPath("test.txt", true) == 21*16*34);
Console.WriteLine($"Part Two: {ShortestPath("today.txt", true)}");

ulong ShortestPath(string fn, bool PartTwo = false) {
    IList<string> rows = File.ReadAllLines(fn).ToList();
    // there are three regions, separated by empty lines

    IList<int> regionStarts = rows.Select((r, i) => (r, i)).Where(t => t.r == "").Select(t => t.i).ToList();
    regionStarts.Insert(0, -1); // add a start for the first region
    ulong rv = 1;
    for (int i = 0; i < regionStarts.Count; i++) {
        int start = regionStarts[i];
        int end = (i == regionStarts.Count-1) ? rows.Count : regionStarts[i+1];
        IList<string> regionRows = rows.Skip(start+1).Take(end-start-1).ToList();
        Region r = new Region(regionRows);
        if(PartTwo) {
            rv *= (ulong)r.Broadcast();
        } else {
            rv *= (ulong)r.Paths();
        }
    }

    return rv;
}

class Region
{
    readonly IList<(int, int)> _paths = new List<(int, int)>();
    readonly IList<(int, int)> _crystals = new List<(int, int)>();
    readonly IList<(int, int)> _robots = new List<(int, int)>();
    readonly IList<(int, int)> _shelters = new List<(int, int)>();

    public Region(IList<string> rows)
    {
        for (int i = 0; i < rows.Count; i++)
        {
            for (int j = 0; j < rows[i].Length; j++)
            {
                switch (rows[i][j])
                {
                    case '.':
                        _paths.Add((i, j));
                        break;
                    case '#':
                        _crystals.Add((i, j));
                        break;
                    case '@':
                        _robots.Add((i, j));
                        break;
                    case 'S':
                        _shelters.Add((i, j));
                        break;
                }
            }
        }
        if (_robots.Count != _shelters.Count)
        {
            Console.WriteLine($"Number of robots ({_robots.Count}) does not match number of shelters ({_shelters.Count})");
        }
    }

    public int Paths()
    {
        int rv = 0;

        foreach ((int, int) p in _robots)
        {
            Queue<(int, int, int)> q = new Queue<(int, int, int)>();
            HashSet<(int, int)> visited = new HashSet<(int, int)>();
            q.Enqueue((p.Item1, p.Item2, 0));
            bool Found = false;
            while (q.Count > 0 && !Found)
            {
                (int, int, int) t = q.Dequeue();
                if (visited.Contains((t.Item1, t.Item2)))
                {
                    continue;
                }
                visited.Add((t.Item1, t.Item2));
                foreach ((int, int) n in Neighbors((t.Item1, t.Item2)))
                {
                    if (_paths.Contains(n))
                    {
                        q.Enqueue((n.Item1, n.Item2, t.Item3 + 1));
                    }
                    if (_shelters.Contains(n))
                    {
                        rv += t.Item3 + 1;
                        Found = true;
                        break;
                    }
                }
            }
        }

        return rv;
    }
    public int Broadcast()
    {
        Queue<(string, IList<(int, int)>)> q = new Queue<(string, IList<(int, int)>)>();
        q.Enqueue((string.Empty, _robots.Select(s => s).ToList()));
        HashSet<int> visited = [ _robots.GetSequenceHashCode()];
        while (q.Count > 0)
        {
            (string path, IList<(int, int)> robots) = q.Dequeue();

            if (robots.All(r => _shelters.Contains(r)))
                return path.Length;

            foreach (char dir in "UDLR")
            {
                IList<(int, int)> newRobots = new List<(int, int)>();
                foreach ((int, int) r in robots)
                {
                    (int, int) newPos = r.Move(dir);
                    if (!_crystals.Contains(newPos))
                    {
                        newRobots.Add(newPos);
                    }
                    else
                    {
                        newRobots.Add(r); // stay in place if blocked
                    }
                }
                int hc = newRobots.GetSequenceHashCode();
                if (visited.Contains(hc))
                    continue;
                visited.Add(hc);
                q.Enqueue((path + dir, newRobots));

            }

        }
        throw new Exception("No solution found");
    }

    static IEnumerable<(int, int)> Neighbors((int, int) p)
    {
        yield return (p.Item1 - 1, p.Item2);
        yield return (p.Item1 + 1, p.Item2);
        yield return (p.Item1, p.Item2 - 1);
        yield return (p.Item1, p.Item2 + 1);
    }
}

static class Extensions
{
    public static int GetSequenceHashCode<T>(this IList<T> sequence)
    {
        const int seed = 487;
        const int modifier = 31;

        unchecked
        {
            return sequence.Aggregate(seed, (current, item) =>
                (current * modifier) + item.GetHashCode());
        }
    }
    
    public static (int, int) Move(this (int, int) p, char d)
    {
        return d switch
        {
            'U' => (p.Item1 - 1, p.Item2),
            'D' => (p.Item1 + 1, p.Item2),
            'L' => (p.Item1, p.Item2 - 1),
            'R' => (p.Item1, p.Item2 + 1),
            _ => throw new ArgumentException($"Invalid direction: {d}"),
        };

    }
    
}