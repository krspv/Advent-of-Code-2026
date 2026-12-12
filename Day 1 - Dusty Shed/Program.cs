// Day 01 - Dusty Shed
using Helpers;
using System.Diagnostics;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Stopwatch stopwatch = new();
PrintHelper.ПечатиНаслов(1, "Dusty Shed");

string fileName = Path.Combine(Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName, "input.txt");





// Read the input
List<int> lstIds = [.. File.ReadAllLines(fileName).Select(Int32.Parse)];




stopwatch.Start();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 1
static Dictionary<int, int> LambdaFn(Dictionary<int, int> dict, int id) {
  dict[id] = dict.GetValueOrDefault(id) + 1;
  return dict;
}

int nProduct = lstIds
    .Aggregate(new Dictionary<int, int>(), LambdaFn)
    .OrderByDescending(kv => kv.Value)
    .Take(3)
    .Aggregate(1, (p, kv) => p * kv.Key);
// Part 1
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиПрвДел(stopwatch.ElapsedMilliseconds, nProduct);





stopwatch.Restart();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 2
nProduct = lstIds
    .Aggregate(new Dictionary<int, int>(), LambdaFn)
    .OrderBy(kv => kv.Value)
    .Take(3)
    .Aggregate(1, (p, kv) => p * kv.Key);
// Part 2
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиВторДел(stopwatch.ElapsedMilliseconds, nProduct);





PrintHelper.ПечатиЕлкаЗаКрај();
