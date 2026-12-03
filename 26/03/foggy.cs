using System.Diagnostics;

Debug.Assert(PartOne("#...#\n.....\n.....\n.....\n#...#") == 1);
Debug.Assert(PartOne(".#..#\n.....\n.....\n.#..#\n.....") == 1);
Debug.Assert(PartOne("#..#\n.##.\n.##.\n#..#") == 2);
Debug.Assert(PartOne("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#") == 2);
Debug.Assert(PartOne("#####\n#####\n#####\n#####\n#####") == 30);

Console.WriteLine($"PartOne: {PartOne(File.ReadAllText("today.txt"))}");

int PartOne(string input) 
{
    IList<(int, int)> trees = input.Split('\n').ToList().Translate();

    int count = 0;
    for (int i = 0; i < trees.Count; ++i)
    {
        (int,int) tl = trees[i];
        foreach((int, int) tr in trees.Where(t => t.Item1 == tl.Item1 && tl.Item2 < t.Item2))
        {
            if (trees.IsSquare(tl, tr))
            {
                count++;
            }
        }
    }
    return count;
}

int PartTwo(string input) 
{
    IList<(int c, int r)> trees = input.Split('\n').ToList().Translate();
    Console.WriteLine($"trees: {string.Join(", ", trees)}");
    int count = 0;
    for (int i = 0; i < trees.Count; ++i)
    {
        (int c,int r) tl = trees[i];
        foreach((int c, int r) tr in trees.Where(t => t.r >= tl.r && t.c > tl.c))
        {
            if (trees.IsOffsetSquare(tl, tr))
            {
                count++;
            }
        }
    }
    return count;
}


Debug.Assert(PartTwo("....#..\n.......\n#......\n.......\n......#\n.......\n..#....")==1);
Debug.Assert(PartTwo("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#") == 6);
Debug.Assert(PartTwo("#.###\n.##.#\n##.##\n.#.#.\n.##.#") == 5);
Debug.Assert(PartTwo("#######\n#######\n#######\n#######\n#######\n#######\n#######") == 196);

Console.WriteLine($"PartTwo: {PartTwo(File.ReadAllText("today.txt"))}");


public static class ForestFunctions
{
    public static bool IsSquare(this IList<(int, int)> trees, (int, int) topleft, (int, int) topright)
    {
        int sidelength = topright.Item2 - topleft.Item2;
        (int, int) bottomleft = (topleft.Item1 + sidelength, topleft.Item2);

        (int, int) bottomright = (topright.Item1 + sidelength, topright.Item2);
        bool answer = trees.Contains(bottomleft) && trees.Contains(bottomright);
        return answer;  
    }

    public static bool IsOffsetSquare(this IList<(int, int)> trees, (int, int) topleft, (int, int) topright)
    {
        (int c, int r) offset = (topright.Item1 - topleft.Item1, topright.Item2 - topleft.Item2);
        (int c, int r) cw = (-offset.r, offset.c);

        (int, int) bottomleft = (topleft.Item1 + cw.Item1, topleft.Item2 + cw.Item2);

        (int, int) bottomright = (topright.Item1 + cw.Item1, topright.Item2 + cw.Item2);

        bool answer = trees.Contains(bottomleft) && trees.Contains(bottomright);
        return answer;  
    }


    public static IList<(int, int)> Translate(this IList<string> input)
    {
        IList<(int, int)> trees = new List<(int, int)>();
        for (int r = 0; r < input.Count; ++r)
        {
            string row = input[r];
            for (int c = 0; c < row.Length; ++c)
            {
                if (row[c] == '#')
                {
                    trees.Add((c, r));
                }
            }
        }
        return trees;
    }
}