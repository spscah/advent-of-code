using System.Text.RegularExpressions;
using System.Diagnostics;

Debug.Assert(PartOne(File.ReadAllLines("test.txt")) == (10185,13797));
Console.WriteLine(PartOne(File.ReadAllLines("today.txt")));

// Debug.Assert(PartOne(File.ReadAllLines("test.txt")) == (10185,13797));
Console.WriteLine(PartOne(File.ReadAllLines("today.txt"), "X"));


(int,int) PartOne(IList<string> lines, string target = "SHOVEL")
{
    IDictionary<string, (int x, int y)> resolved = new Dictionary<string, (int x, int y)>();
    IDictionary<string, string> data = new Dictionary<string, string>();
    foreach(string line in lines)
    {
        IList<string> parts = [.. line.Split(" is ")];
        data[parts[0]] = parts[1];
    }
    // grab the resolved points first
    foreach(string line in lines)
    {
        Match m1 = Regex.Match(line, @"^([A-Z]+) is at (\d+),(\d+)$");
        if (!m1.Success)
            continue;
        string  id = m1.Groups[1].Value;
        int x = int.Parse(m1.Groups[2].Value);
        int y = int.Parse(m1.Groups[3].Value);
        resolved[id] = (x, y);
    }
    // now we can work backwards from the target (SHOVEL in part one) to resolve only the interesting points
    Stack<string> st = new Stack<string>();
    st.Push(target);
    while(st.Count > 0 && !resolved.ContainsKey(target))
    {
        // grab the next subject to resolve
        string subject = st.Pop();
        if (!resolved.ContainsKey(subject))
        {
            if (!data.ContainsKey(subject))
            {
                foreach(var pair in data.Where(kv => kv.Value.Contains(subject) && !st.Contains(kv.Key)))
                {
                    var m4 = Regex.Match(pair.Value, @"^between ([A-Z]+) and ([A-Z]+)$");
                    if (m4.Success)
                    {
                        string a = m4.Groups[1].Value;
                        string b = m4.Groups[2].Value;
                        if(a == subject)
                        {
                            data[subject] = $"extrapolated from {b} and {pair.Key}";
                            st.Push(subject);
                            st.Push(b);
                            st.Push(pair.Key);                            
                            break;
                        }
                        if(b == subject)
                        {
                            data[subject] = $"extrapolated from {pair.Key} and {a}";
                            st.Push(subject);
                            st.Push(a);
                            st.Push(pair.Key);                            
                            break;
                        }                        
                    }
                    var m5 = Regex.Match(pair.Value, @"^([+-]?\d+),([+-]?\d+) from ([A-Z]+)$");
                    if (m5.Success)
                    {
                        int dx = int.Parse(m5.Groups[1].Value);
                        int dy = int.Parse(m5.Groups[2].Value);
                        string from = m5.Groups[3].Value;
                        if(from == subject)
                        {
                            data[subject] = $"{-dx},{-dy} from {pair.Key}";
                            st.Push(subject);
                            st.Push(pair.Key);                            
                        }
                        break;
                    }

                    
                }
                continue;
            }
            // we need to grab the ingredients for this point first
            // it is either an offset 
            var m2 = Regex.Match(data[subject], @"^([+-]?\d+),([+-]?\d+) from ([A-Z]+)$");
            if (m2.Success)
            {
                int dx = int.Parse(m2.Groups[1].Value);
                int dy = int.Parse(m2.Groups[2].Value);
                string from = m2.Groups[3].Value;
                if (resolved.ContainsKey(from))
                {
                    resolved[subject] = (resolved[from].x + dx, resolved[from].y + dy);                        
                }
                else
                {
                    // we need to resolve the from point first, so we push it second 
                    st.Push(subject);
                    st.Push(from);
                }
            }

            // or its a halfway point
            var m3 = Regex.Match(data[subject], @"^between ([A-Z]+) and ([A-Z]+)$");                    
            if (m3.Success)
            {
                string a = m3.Groups[1].Value;
                string b = m3.Groups[2].Value;
                if (resolved.ContainsKey(a) && resolved.ContainsKey(b))
                {
                    resolved[subject] = ((resolved[a].x + resolved[b].x) / 2, (resolved[a].y + resolved[b].y) / 2);
                }
                else
                {
                    // we need to resolve the two points point first, so we push them second and third 
                    st.Push(subject);
                    st.Push(a);
                    st.Push(b);
                }
            }            

            // new for part two, we can also have extrapolated points
            var m6 = Regex.Match(data[subject], @"^extrapolated from ([A-Z]+) and ([A-Z]+)$");                    
            if (m6.Success)
            {
                string a = m6.Groups[1].Value;
                string b = m6.Groups[2].Value;
                if (resolved.ContainsKey(a) && resolved.ContainsKey(b))
                {
                    resolved[subject] = (2 * resolved[b].x - resolved[a].x, 2 * resolved[b].y - resolved[a].y);                    
                }
                else
                {
                    // we need to resolve the two points point first, so we push them second and third 
                    st.Push(subject);
                    st.Push(a);
                    st.Push(b);
                }
            }
        }        
    }
    return resolved.TryGetValue(target, out var result) ? result : (-1, -1);
}

