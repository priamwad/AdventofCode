
Console.WriteLine(solveProblemPart2());
static List<String> readThroughInput()
{
    string fileName = "input.txt";
    string folderPath = "InputFile";
    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderPath, fileName);
    List<String> inputs = new List<String>();
    try
    {
        using (StreamReader reader = new StreamReader(fullPath))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                inputs.Add(line);
            }
        }
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("The specified file was not found.");
    }

    return inputs;
}

static int solveProblemPart1()
{
    var inputs = readThroughInput();
    if (inputs.Count == 0)
    {
        return 0;
    }
    else if (inputs.Count == 3)
    {
        return int.Parse(inputs[0]) * int.Parse(inputs[1]) * int.Parse(inputs[2]);
    }
    else
    {
        Dictionary<int, int> parseInputs = new Dictionary<int, int>();
        foreach (var input in inputs)
        {
            int parseInput = int.Parse(input);
            if (parseInputs.ContainsKey(parseInput))
            {
                parseInputs[parseInput] = parseInputs[parseInput] + 1;
            }
            else
            {
                parseInputs.Add(parseInput, 1);
            }
        }
        //Now that we have a hashmap of number and frequency
        // We can either sort which adds nlogn rather avoid this
        // however we can just linear scan and have 3 variables most freq, 2nd most freq, 3rd most freq
        int first = 0, second = 0, third = 0;
        int fnum = 0, snum = 0, tnum = 0;

        foreach (var (key, value) in parseInputs)
        {
            Console.WriteLine($"{key} {value}");
            if (value > first)
            {
                third = second;
                tnum = snum;
                second = first;
                snum = fnum;
                first = value;
                fnum = key;
            }
            else if (value > second)
            {
                third = second;
                tnum = snum;
                second = value;
                snum = key;
            }
            else if (value > third)
            {
                third = value;
                tnum = key;
            }
        }
        Console.WriteLine($"{fnum},{snum},{tnum}");
        return fnum * snum * tnum;
    }


}


static int solveProblemPart2()
{
    var inputs = readThroughInput();
    if (inputs.Count == 0)
    {
        return 0;
    }
    else if (inputs.Count == 3)
    {
        return int.Parse(inputs[0]) * int.Parse(inputs[1]) * int.Parse(inputs[2]);
    }
    else
    {
        Dictionary<int, int> parseInputs = new Dictionary<int, int>();
        foreach (var input in inputs)
        {
            int parseInput = int.Parse(input);
            if (parseInputs.ContainsKey(parseInput))
            {
                parseInputs[parseInput] = parseInputs[parseInput] + 1;
            }
            else
            {
                parseInputs.Add(parseInput, 1);
            }
        }
        //Now that we have a hashmap of number and frequency
        // We can either sort which adds nlogn rather avoid this
        // however we can just linear scan and have 3 variables most freq, 2nd most freq, 3rd most freq
        int first = 100000, second = 100000, third = 100000;
        int fnum = 100000, snum = 100000, tnum = 100000;

        foreach (var (key, value) in parseInputs)
        {
            Console.WriteLine($"{key} {value}");
            if (value < first)
            {
                third = second;
                tnum = snum;
                second = first;
                snum = fnum;
                first = value;
                fnum = key;
            }
            else if (value < second)
            {
                third = second;
                tnum = snum;
                second = value;
                snum = key;
            }
            else if (value < third)
            {
                third = value;
                tnum = key;
            }
        }
        Console.WriteLine($"{fnum},{snum},{tnum}");
        return fnum * snum * tnum;
    }


}

