using System.Diagnostics;

Debug.Assert(PartOne(true) == 186276);
Console.WriteLine($"PartOne: {PartOne(false)}");

Debug.Assert(PartTwo(true) == 193050);
Console.WriteLine($"PartTwo: {PartTwo(false)}");

IDictionary<int, int> GenerateCounter(IList<int> input)
{
    IDictionary<int, int> counts = new Dictionary<int, int>();
    foreach (int i in input)
    {
        if (!counts.ContainsKey(i))
            counts[i] = 0;
        ++counts[i];
    }
    return counts;
}

long PartOne(bool test)
{
    return GenerateCounter(AsListOfIntegers(test)).OrderByDescending(v => v.Value).Select(v => v.Key).ToList().Take(3).Aggregate(1, (a, b) => a * b);
}

long PartTwo(bool test)
{
    return GenerateCounter(AsListOfIntegers(test)).OrderBy(v => v.Value).Select(v => v.Key).ToList().Take(3).Aggregate(1, (a, b) => a * b);
}


static string GetTodaysData(bool test, string touse = null)
{
    string filename = test ? "test.txt" : "today.txt";
    if (test && touse != null)
    {
        filename = touse;
    }
    return File.ReadAllText(filename);
}
static IList<string> AsListOfStrings(bool test = false, bool notrim = false)
{
    return GetTodaysData(test).TrimEnd().Split('\n').Select(l => notrim ? l : l.Trim()).ToList();
}

static IList<int> AsListOfIntegers(bool test = false)
{
    return AsListOfStrings(test).Select(i => Convert.ToInt32(i)).ToList();
}
