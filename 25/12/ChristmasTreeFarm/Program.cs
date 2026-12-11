using System.Diagnostics;
using AdventOfCode.Lib;

IList<string> test = CommonFunctions.AsListOfStrings(true);
IList<string> today = CommonFunctions.AsListOfStrings(false);

Debug.Assert(Part1(test) == 4277556);
Console.WriteLine($"Part 1: {Part1(today)}");

IList<string> test2 = CommonFunctions.AsListOfUntrimmedStrings(true);
IList<string> today2 = CommonFunctions.AsListOfUntrimmedStrings(false);

Debug.Assert(Part2(test2) == 3263827);
Console.WriteLine($"Part 2: {Part2(today2)}");


long Part1(IList<string> input)
{