// Day 02 - Fulminating Farmland
using Helpers;
using System.Diagnostics;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Stopwatch stopwatch = new();
PrintHelper.ПечатиНаслов(2, "Fulminating Farmland");

string fileName = Path.Combine(Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName, "input.txt");





// Read the input
string program = File.ReadAllText(fileName);





stopwatch.Start();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 1
const string SIX_CLR = "roygbv";
Dictionary<char, int> pos = [];

for (int i = 0; i < SIX_CLR.Length; ++i)
  pos[SIX_CLR[i]] = i;

int Dist(char chFrom, char chTo) => pos[chTo] > pos[chFrom]
  ? pos[chTo] - pos[chFrom]
  : SIX_CLR.Length + pos[chTo] - pos[chFrom];

var (nDistPassed, chFrom) = (0, 'r');
foreach (char chTo in program) {
  nDistPassed += Dist(chFrom, chTo);
  chFrom = chTo;
}
// Part 1
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиПрвДел(stopwatch.ElapsedMilliseconds, nDistPassed);





stopwatch.Restart();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 2
var counts = program
  .Aggregate([], (Dictionary<char, int> dict, char ch) => {
    dict[ch] = dict.GetValueOrDefault(ch) + 1;
    return dict;
  });

(nDistPassed, chFrom) = (0, 'r');

while (counts.Count > 0) {
  char chTo = counts.Keys.MaxBy(ch => Dist(chFrom, ch));
  nDistPassed += Dist(chFrom, chTo) + (counts[chTo] - 1) * SIX_CLR.Length;
  chFrom = chTo;
  counts.Remove(chTo);
}
// Part 2
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиВторДел(stopwatch.ElapsedMilliseconds, nDistPassed);





PrintHelper.ПечатиЕлкаЗаКрај();
