using System.Diagnostics;
using System.IO;


Debug.Assert(PartOne("test.txt") == 6);
Console.WriteLine($"Part One: {PartOne("today.txt")}");

Debug.Assert(PartTwo("test.txt", [(11,20),(10,22),(12,20)], 7) == (12, 22));
Console.WriteLine($"Part Two: {PartTwo("today.txt", [(47,30),(29,59),(56,35)], 2026)}");

int PartOne(string file)
{
    (IList<(int,int)> pairs, HashSet<int> indices) = ReadInput(file);

    IList<(int,int)> intersection = null;

    foreach (int i in indices)
    {
        if (2 == pairs.Count(p => p.Item1 == i || p.Item2 == i))
        {
            IList<(int,int)> path = GetShortestDistances(i, pairs);
            intersection = intersection == null ? path : [.. intersection.Intersect(path)];
        }
    }
    return intersection.Count == 1 ? intersection.First().Item1 : -1;
}

(int,int) PartTwo(string file, IList<(int,int)> three, int fourth)
{
    (IList<(int,int)> pairs, HashSet<int> indices) = ReadInput(file);

    // get shortest distances from the fourth point to all other points
    IList<(int,int)> fourthDistances = GetShortestDistances(fourth, pairs);

    // find the distances to 1, 2 and 3
    IList<(int,int)> threeDistances = [.. fourthDistances.Where(p => p.Item1 <= 3).OrderBy(p => p.Item1)];

    // node 1 is at three[0] find all cordinates that are the manhattan distance from three[0] as node 1 to fourth 
    IList<(int,int)> isoPoints = GenerateIsoManhattanPoints(three[2], threeDistances[2].Item2);

    var i2 = isoPoints.Intersect(GenerateIsoManhattanPoints(three[0], threeDistances[0].Item2)).ToList();
    var i3 = i2.Intersect(GenerateIsoManhattanPoints(three[1], threeDistances[1].Item2)).ToList();

    if (i3.Count == 1)
        return i3.First();

    // the iso-diamonds overlap along a diagonal: bootstrap more anchors.
    // any node that trilaterates to a single point from the known anchors becomes an anchor itself.
    Dictionary<int,(int,int)> known = new() { [1] = three[0], [2] = three[1], [3] = three[2] };
    Dictionary<int,Dictionary<int,int>> distCache = new();
    Dictionary<int,int> DistancesFrom(int n) =>
        distCache.TryGetValue(n, out var d) ? d
            : distCache[n] = GetShortestDistances(n, pairs).ToDictionary(p => p.Item1, p => p.Item2);

    // graph distance is symmetric, so the fourth node's BFS already gives its distance to every anchor
    Dictionary<int,int> fourthLookup = fourthDistances.ToDictionary(p => p.Item1, p => p.Item2);
    IList<(int,int)> candidates = i3;

    while (true)
    {
        Dictionary<int,(int,int)> found = new();
        foreach (int n in indices.Where(i => !known.ContainsKey(i)))
        {
            IList<(int,int)>? position = Trilaterate(known, k => DistancesFrom(k)[n]);
            if (position?.Count == 1)
                found[n] = position[0];
        }
        if (found.Count == 0)
            throw new InvalidOperationException($"Stuck with {candidates.Count} candidates");

        foreach (var (n, pt) in found)
            known[n] = pt;

        candidates = Trilaterate(known, k => fourthLookup[k], candidates)!;
        if (candidates.Count == 1)
            return candidates[0];
    }
}

// intersect the iso-Manhattan diamonds around each anchor; stops early once one or no points remain
IList<(int,int)>? Trilaterate(Dictionary<int,(int,int)> anchors, Func<int,int> distanceTo, IList<(int,int)>? start = null)
{
    HashSet<(int,int)>? remaining = start == null ? null : [.. start];
    foreach (var (node, pt) in anchors)
    {
        int d = distanceTo(node);
        if (remaining == null)
            remaining = [.. GenerateIsoManhattanPoints(pt, d)];
        else
            remaining.RemoveWhere(p => ManhattanDistance(p, pt) != d);
        if (remaining.Count <= 1)
            break;
    }
    return remaining?.ToList();
}

IList<(int,int)> GenerateIsoManhattanPoints((int,int) pt, int md)
{
    IList<(int,int)> points = new List<(int,int)>();
    for(int i = 0; i <= md; i++)
    {
        points.Add((pt.Item1 + i, pt.Item2 + (md - i)));
        points.Add((pt.Item1 + i, pt.Item2 - (md - i)));
        points.Add((pt.Item1 - i, pt.Item2 + (md - i)));
        points.Add((pt.Item1 - i, pt.Item2 - (md - i)));
    }
    return points.Distinct().ToList();
}

int ManhattanDistance((int,int) a, (int,int) b)
{
    return Math.Abs(a.Item1 - b.Item1) + Math.Abs(a.Item2 - b.Item2);
}

(IList<(int,int)> pairs, HashSet<int> indices) ReadInput(string file)
{
    IList<(int,int)> pairs = new List<(int,int)>();
    HashSet<int> indices = new HashSet<int>();
    
    foreach (string line in File.ReadAllLines(file))
    {
        IList<string> parts = line.Split('-').ToList();
        int f = Int32.Parse(parts[0]);
        foreach (int t in parts[1].Split(',').Select(int.Parse).ToList())
        {
            if(f < t)            
                pairs.Add((f, t));
            else
                pairs.Add((t, f));                       
            indices.Add(f);
            indices.Add(t);
        }
    }
    return (pairs, indices);
}


IList<(int,int)> GetShortestDistances(int start, IList<(int,int)> pairs)
{
    IList<(int,int)> path = [(start,0)];
    IList<int> visited = [start];
    Queue<int> q = new();
    q.Enqueue(start);
    while (q.Count > 0)
    {
        
        int next = q.Dequeue();
        int d = path.First(p => p.Item1 == next).Item2;
        foreach (var p in 
            pairs.Where(p => (p.Item1 == next && !visited.Contains(p.Item2)) 
                || (p.Item2 == next && !visited.Contains(p.Item1))))
        {
            q.Enqueue(p.Item1 == next ? p.Item2 : p.Item1);
            visited.Add(p.Item1 == next ? p.Item2 : p.Item1);
            path.Add((p.Item1 == next ? p.Item2 : p.Item1, d+1));
        }   
    }
    return path;
}