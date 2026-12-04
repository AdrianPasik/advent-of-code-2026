using System.Security.Cryptography.X509Certificates;

string[] input = await File.ReadAllLinesAsync("1.txt", CancellationToken.None);
List<int> numbers = [.. input.Select(s => int.Parse(s.Trim()))];

Dictionary<int, int> occurences = [];
numbers.ForEach(element =>
{
    if (occurences.ContainsKey(element))
    {
        occurences[element] = ++occurences[element];
    }
    else
    {
        occurences.Add(element, 1);
    } 
});


var ordered = occurences.OrderByDescending(p => p.Value).Take(3).ToList();
Console.WriteLine("Most occurrences");
Console.WriteLine(string.Join(",", ordered.Select(p => $"Number {p.Key} + Value {p.Value}")));
Console.WriteLine(ordered[0].Key * ordered[1].Key * ordered[2].Key );

var reverse = occurences.OrderBy(p => p.Value).Take(3).ToList();
Console.WriteLine("Least occurences");
Console.WriteLine(string.Join(",", reverse.Select(p => $"Number {p.Key} + Value {p.Value}")));
Console.WriteLine(reverse[0].Key * reverse[1].Key * reverse[2].Key );
