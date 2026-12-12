using System.Text.RegularExpressions;
using System.Diagnostics;

Debug.Assert(PartOne(2026, "test.txt") == 3545);
Console.WriteLine(PartOne(2026, "today.txt"));

Debug.Assert(PartTwo("test.txt") == 40);
Console.WriteLine(PartTwo("today.txt"));

long PartOne(long value, string filePath)
{
    IList<string> lines = File.ReadAllLines(filePath).ToList();
    IList<Func<long, long>> operations = new List<Func<long, long>>();
    
    foreach(string line in lines)
    {
        var m = Regex.Match(line, @"acc\s*=\s*acc\s*([+-])\s*(-?\d+)\s+if\s+acc\s*([<>])\s*(-?\d+)");
        if (m.Success)
        {
            string op = m.Groups[1].Value;
            long delta = long.Parse(m.Groups[2].Value);
            string comp = m.Groups[3].Value;
            long limit = long.Parse(m.Groups[4].Value);
            if (comp == "<" && op == "+")             
                operations.Add((x) => x < limit ? x + delta : x);
            else if (comp == "<" && op == "-")
                operations.Add((x) => x < limit ? x - delta : x);
            else if (comp == ">" && op == "+")
                operations.Add((x) => x > limit ? x + delta : x);
            else if (comp == ">" && op == "-")
                operations.Add((x) => x > limit ? x - delta : x);
            
            continue;
        } 
         var m2 = Regex.Match(line, @"acc\s*=\s*(-?\d+)\s*-\s*acc\s+if\s+acc\s*([<>])\s*(-?\d+)");
         if (m2.Success)
         {
             long n = long.Parse(m2.Groups[1].Value);
             string comp = m2.Groups[2].Value;
             long limit = long.Parse(m2.Groups[3].Value);
             if (comp == "<")
                 operations.Add((x) => x < limit ? n - x : x);
             else if (comp == ">")
                 operations.Add((x) => x > limit ? n - x : x);
             
             continue;
         }

        var m3 = Regex.Match(line, @"(-?\d+)\s*-\s*acc");
        if (m3.Success)
        {
            long n = long.Parse(m3.Groups[1].Value);
            operations.Add((x) => n - x);
            continue;
        } 
        var m4 = Regex.Match(line, @"acc\s*\+\s*(-?\d+)\s*$");
        if (m4.Success)
        {
            long n = long.Parse(m4.Groups[1].Value);
            operations.Add((x) => x + n);
            continue;
        }        
    }

    foreach (var op in operations)
    {
        value = op(value);
    }

    return value; 
}

int PartTwo(string filePath)
{
    IList<string> lines = File.ReadAllLines(filePath).ToList();
    IList<(bool, Func<long, long>)> operations = new List<(bool, Func<long, long>)>();
    
    foreach(string line in lines)
    {
        bool isConditional = line.Contains("if");
        var m = Regex.Match(line, @"acc\s*=\s*acc\s*([+-])\s*(-?\d+)");        
        if (m.Success)
        {
            string op = m.Groups[1].Value;
            long delta = long.Parse(m.Groups[2].Value);
            if (op == "+")
                operations.Add((isConditional, (x) => x - delta));
            else
                operations.Add((isConditional, (x) => x + delta));
            continue;
        } 
        var m2 = Regex.Match(line, @"(-?\d+)\s*-\s*acc");
         if (m2.Success)
         {
            long n = long.Parse(m2.Groups[1].Value);
            operations.Add((isConditional, (x) => n - x));    
            continue;
         }
    }
    operations = operations.Reverse().ToList();
    IList<long> values = [2026];
    foreach (var op in operations)
    {
        IList<long> newValues = new List<long>();
        foreach (var v in values)
        {
            newValues.Add(op.Item2(v));
            if (op.Item1) 
            {
                newValues.Add(v);
            }
        }
        values = newValues;
    }

    values = values.Distinct().ToList();

    var rv = values.Select(v => PartOne(v, filePath)).ToList();
    

    int result = rv.Count(x => x == 2026);
    return result;
}