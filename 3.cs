int calculateSquares(string[] lines)
{
    int squares = 0;
    for(int i = 0; i < lines.Length; i++)
    {
        for(int j = 0; j < lines[i].Length; j++)
        {
            if(lines[i][j] != '#')
            {
                continue;
            }
            for(int k = j + 1; k < lines[i].Length; k++)
            {
                if (lines[i][k] != '#')
                {
                    continue;
                }
                int lowerIIndex = i + k - j;
                if (lowerIIndex >= lines.Length)
                {
                    continue;
                }
                if (lines[lowerIIndex][j] == '#' && lines[lowerIIndex][k] == '#')
                {
                    //Console.WriteLine($"Line, LowerLine, j, k => {i}-{lowerIIndex}-{j}-{k}");
                    ++squares;
                    continue;
                }
            }
        }
    }

    return squares;
}


Console.WriteLine("Test cases first scenario");
string[] testLines = [
    "#...#",
    ".....",
    ".....",
    ".....",
    "#...#"
];
Console.WriteLine($"Test 1 Squares (1): {calculateSquares(testLines)}");

testLines = [
    "#.###",
    ".##.#",
    "##.##",
    ".#.#.",
    ".##.#"
];
Console.WriteLine($"Test 2 Squares (1): {calculateSquares(testLines)}");

testLines = [
    "#.#.#",
    ".....",
    "#.#.#",
    ".....",
    "#.#.#"
];
Console.WriteLine($"Test 2 Squares (5): {calculateSquares(testLines)}");
testLines = [
    "#####",
    "#####",
    "#####",
    "#####",
    "#####"
];
Console.WriteLine($"Test 2 Squares (30): {calculateSquares(testLines)}");
string[] input = File.ReadAllLines("3.txt");
Console.WriteLine($"Squares on main input => {calculateSquares(input)}");