using System.Diagnostics;

Debug.Assert(PartOne(File.ReadAllText("test.txt")) == 4268);
Console.WriteLine(PartOne(File.ReadAllText("today.txt")));

Debug.Assert(PartOne(File.ReadAllText("test.txt"), true) == 35332647);
Console.WriteLine(PartOne(File.ReadAllText("today.txt"), true));

int PartOne(string input, bool partTwo = false)
{
    IList<Func<int, int>> operations = new List<Func<int, int>>();
    foreach (string item in input.Split(" "))
    {
        string instruction = item.Replace("[", "").Replace("]", "");

        if(instruction == "bksp") 
            operations.Add(Backspace(0));
        else if(instruction.StartsWith("oct"))
            operations.Add(Octal(0));
        else if(instruction.Length > 1 && instruction[1] == '-')
            operations.Add(Replace(int.Parse(instruction.First().ToString()), int.Parse(instruction.Last().ToString()))); 
        else if(instruction[0] == '*')
            operations.Add(Multiply(int.Parse(instruction[1].ToString())));
        else if(instruction[0] == '/')
            operations.Add(Divide(int.Parse(instruction[1].ToString())));
        else
            operations.Add(Append(int.Parse(instruction[0].ToString())));
    }

    IList<int> results = new List<int>();
    results.Add(0);
    Queue<(int, int)> q = new Queue<(int, int)>();
    q.Enqueue((0, 0));
    while(q.Count > 0)
    {
        (int current, int index) = q.Dequeue();
        if(index < 3 || partTwo)
        {
            foreach(Func<int, int> operation in operations)
            {
                int next = operation(current);
                if(!results.Contains(next))
                {
                    if(next >= 10000)
                        continue;
                    results.Add(next);
                    q.Enqueue((next, index + 1));
                }
            }
            
        }
    }

    results = results.OrderBy(x => x).ToList();

    return results.Sum();

}


Func<int, int> Append(int digit)
{
    return new Func<int, int>(incoming => AppendDigit(incoming, digit));
}

int AppendDigit(int number, int digit)
{
    return number * 10 + digit;
}

Func<int, int> Multiply(int digit)
{
    return new Func<int, int>(incoming => incoming * digit);
}


Func<int, int> Divide(int digit)
{
    return new Func<int, int>(incoming => incoming / digit);
}

Func<int, int> Replace(int a, int b)
{
    return new Func<int,  int>(incoming => ReplaceDigits(incoming, a, b));
}

int ReplaceDigits(int number, int a, int b)
{
    var digits = number.ToString();
    digits = digits.Replace(a.ToString(), b.ToString()); 

    return int.Parse(digits);
}

Func<int, int> Octal(int incoming)
{
    return new Func<int, int>(ConvertToOctal);
}

int ConvertToOctal(int number)
{
    var octal = Convert.ToString(number, 8);    
    return Convert.ToInt32(octal);
}


Func<int, int> Backspace(int digit)
{
    return new Func<int, int>(incoming => incoming / 10);
}
