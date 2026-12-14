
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
    // ok so example obbvb
    // when r goes to o the o's value is greater than r's value so its just a simple addition
    // when o goes to b the b's value is greater than r's same thing simple add
    // when b goes to b well thats a full circle so += 6
    // when b goes to v same case simple add
    // when v goes to b, v's value is bigger so we know we need to make repeat
    // to solve this we can go from v back to v which is 6 but then go backwards which is 
    // v's value - b's value so 6 - 1 = 5
    var pattern = new Dictionary<char, int> { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };
    var charArray = readThroughInput()[0].ToCharArray();
    int count = 0;
    char currentState = 'r';
    foreach (char nextState in charArray)
    {
        int currentStateValue = pattern[currentState];
        int nextStateValue = pattern[nextState];
        if (currentState == nextState)
        {
            count += 6;
            currentState = nextState;
        }
        else if (currentStateValue < nextStateValue)
        {
            count += nextStateValue - currentStateValue;
            currentState = nextState;

        }
        else if (currentStateValue > nextStateValue)
        {
            count += nextStateValue - currentStateValue + 6;
            currentState = nextState;
        }

    }
    return count;
}

static int solveProblemPart2()
{
    //hmm we can sort the input text based on the weight of each value in pattern hashmap
    // however that n log n but that would be too easy
    // trying to find the most efficient algo that I can think would be initialize a frequencies hashmap
    // with rvbgyo in that order, i just performed a sort since n = 6 so 6 log 6 which is way faster than sorting the input where when n > 6 will
    // be infinitely slower. after that its just resuing logic from part 1
    var pattern = new Dictionary<char, int> { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };
    var charArray = readThroughInput()[0].ToCharArray();
    var frequencies = new Dictionary<char, int> { { 'r', 0 }, { 'v', 0 }, { 'b', 0 }, { 'g', 0 }, { 'y', 0 }, { 'o', 0 } }; ;

    foreach (char c in charArray)
    {
        if (frequencies.ContainsKey(c))
        {
            frequencies[c]++;
        }
    }
    int count = 0;
    char currentState = 'r';

    // run through the frequencies hashmap
    foreach (var (key, value) in frequencies)
    {
        for (int i = 0; i < value; i++)
        {
            Console.WriteLine($"{currentState},{key}");
            int currentStateValue = pattern[currentState];
            int nextStateValue = pattern[key];
            //int nextState
            if (currentState == key)
            {
                Console.WriteLine("distance is 6");
                count += 6;
            }
            else if (currentStateValue < nextStateValue)
            {
                Console.WriteLine($"distance is {nextStateValue - currentStateValue}");
                count += nextStateValue - currentStateValue;
                currentState = key;
            }
            else if (currentStateValue > nextStateValue)
            {
                Console.WriteLine($"distance is {nextStateValue - currentStateValue + 6}");
                count += nextStateValue - currentStateValue + 6;
                currentState = key;
            }
        }
    }
    return count;
}
Console.WriteLine(solveProblemPart2());