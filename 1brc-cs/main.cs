
using Microsoft.VisualBasic;

var r = new Dictionary<String, Data>(10000, StringComparer.Ordinal);
var lookup = r.GetAlternateLookup<ReadOnlySpan<char>>();
// Hamburg;12.0
var FilePath = "../measurements1B.txt";

var file = File.Open($"{FilePath}", options: new() { Options = FileOptions.SequentialScan });
var reader = new StreamReader(file);

string line;

while ((line = reader.ReadLine()!) is not null)
{
    // var span = new ReadOnlySpan<string>(in line);
    var span = line.AsSpan();
    var parts = span.Split(';');

    parts.MoveNext();
    var city = span[parts.Current];
    var tempr = parts.MoveNext();
    var temp = span[parts.Current];

    if (lookup.TryGetValue(city, out var data))
    {
        var value = decimal.Parse(temp);
        data.Min = Math.Min(data.Min, value);
        data.Max = Math.Max(data.Max, value);
        data.Mean = (data.Mean + value) / 2;
    }
    else
    {
        lookup.TryAdd(city, new Data());
    }
}

foreach (var entry in r.OrderBy(x => x.Key))
{
    Console.WriteLine($"{entry.Key}={entry.Value.Min}/{entry.Value.Mean:F2}/{entry.Value.Max}");
}

class Data
{
    public decimal Min = 999;
    public decimal Max = -999;
    public decimal Mean = -999;
}