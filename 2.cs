using System.Text;

int calculateWayPoint(char begin, char end)
{
    const string waypoint = "roygbv";
    int beginIndex = waypoint.IndexOf(begin);
    int endIndex = waypoint.IndexOf(end);
    if(beginIndex == -1 || endIndex == -1)
    {
        throw new ArgumentException("Something is clearly wrong here");
    }
    
    if (beginIndex == endIndex)
    {
        return 6;
    }
    if (beginIndex < endIndex)
    {
        return endIndex - beginIndex;
    }
    if (beginIndex > endIndex )
    {
        return waypoint.Length - (beginIndex + 1) + endIndex + 1;
    }
    throw new ArgumentOutOfRangeException();
}

int calculateDistance(string wayPoints)
{
    if (wayPoints.Length < 1)
    {
        throw new ArgumentNullException("?");
    }
    int distance = 0;
    int i = 0;
    distance += calculateWayPoint('r', wayPoints[0]);
    while(i < wayPoints.Length - 1)
    {
        distance += calculateWayPoint(wayPoints[i], wayPoints[i+1]);
        ++i;
    }
    return distance;
}

string swapForMaximumInput(string originalWayPoint)
{
    const string startingPoint = "r";
    const string waypoint = "oygbv";
    string maximumDistances = startingPoint + new string(waypoint.Reverse().ToArray());
    StringBuilder sb = new StringBuilder(originalWayPoint);
    int iterator = 0;
    for(int i = 0; i < maximumDistances.Length; i++)
    {
        for(int j = iterator; j < sb.Length; j++)
        {
            if(sb[j] == maximumDistances[i])
            {
                char temp = sb[iterator];
                sb[iterator] = sb[j];
                sb[j] = temp;
                ++iterator;
            }
        }
    }
    return sb.ToString();
}



Console.WriteLine("Test cases first scenario");
Console.WriteLine($"ro=1 {calculateWayPoint('r', 'o')}");
Console.WriteLine($"ob=3 {calculateWayPoint('o', 'b')}");
Console.WriteLine($"bb=6 {calculateWayPoint('b','b')}");
Console.WriteLine($"bv=1 {calculateWayPoint('b','v')}");
Console.WriteLine($"vb=5 {calculateWayPoint('v','b')}");

Console.WriteLine($"roygbv=11 {calculateDistance("roygbv")}");
Console.WriteLine($"vbgyor=30 {calculateDistance("vbgyor")}");
Console.WriteLine($"vvvvvv=35 {calculateDistance("vvvvvv")}");
Console.WriteLine("Test cases second scenario");
Console.WriteLine($"rybryb=rrbbyy {swapForMaximumInput("rybryb")}");
Console.WriteLine($"vrvbvg=rvvvbg {swapForMaximumInput("vrvbvg")}");
Console.WriteLine($"rybryb=32 {calculateDistance(swapForMaximumInput("rybryb"))}");
Console.WriteLine($"vrvbvg=33 {calculateDistance(swapForMaximumInput("vrvbvg"))}");
Console.WriteLine($"groovyyoyo=55 {calculateDistance(swapForMaximumInput("groovyyoyo"))}");
Console.WriteLine($"roygbvroygbvroygbv=103 {calculateDistance(swapForMaximumInput("roygbvroygbvroygbv"))}");

var input = await File.ReadAllTextAsync("2.txt");
Console.WriteLine($"Input normal {calculateDistance(input)}");
Console.WriteLine($"Input rearrange {calculateDistance(swapForMaximumInput(input))}");


