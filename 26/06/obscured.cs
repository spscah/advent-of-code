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

    // the iso-diamonds overlap along a diagonal, so use the grid corners as extra anchors
    IList<int> corners = [.. indices.Where(i => pairs.Count(p => p.Item1 == i || p.Item2 == i) == 2)];

    // distances from each of the known nodes 1, 2 and 3 to every node
    IList<Dictionary<int,int>> anchorDistances = [.. Enumerable.Range(1, 3)
        .Select(n => GetShortestDistances(n, pairs).ToDictionary(p => p.Item1, p => p.Item2))];

    // candidate coordinates for each corner, triangulated the same way as the fourth node
    IList<IList<(int,int)>> cornerCandidates = [.. corners.Select(c =>
        (IList<(int,int)>)[.. Enumerable.Range(0, 3)
            .Select(a => GenerateIsoManhattanPoints(three[a], anchorDistances[a][c]))
            .Aggregate((acc, pts) => [.. acc.Intersect(pts)])])];

    // opposite corners are 2 * side apart
    int side = GetShortestDistances(corners[0], pairs).Max(p => p.Item2) / 2;

    Dictionary<int,int> fourthLookup = fourthDistances.ToDictionary(p => p.Item1, p => p.Item2);

    foreach (var c0 in cornerCandidates[0])
    foreach (var c1 in cornerCandidates[1])
    foreach (var c2 in cornerCandidates[2])
    foreach (var c3 in cornerCandidates[3])
    {
        (int,int)[] placed = [c0, c1, c2, c3];
        var xs = placed.Select(p => p.Item1).Distinct().ToList();
        var ys = placed.Select(p => p.Item2).Distinct().ToList();
        if (xs.Count != 2 || ys.Count != 2 || Math.Abs(xs[0] - xs[1]) != side || Math.Abs(ys[0] - ys[1]) != side)
            continue;

        // keep the candidate whose distances to the placed corners match the graph distances
        var matches = i3.Where(pt => Enumerable.Range(0, 4)
            .All(k => ManhattanDistance(pt, placed[k]) == fourthLookup[corners[k]])).ToList();
        if (matches.Count == 1)
            return matches.First();
    }

    return (-1, -1);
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