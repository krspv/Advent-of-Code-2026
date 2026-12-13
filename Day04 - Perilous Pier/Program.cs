// Day 04 - Perilous Pier
using Helpers;
using System.Diagnostics;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Stopwatch stopwatch = new();
PrintHelper.ПечатиНаслов(4, "Perilous Pier");

string fileName = Path.Combine(Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName, "input.txt");





// Read the input
List<string> instructions = [.. File.ReadAllLines(fileName)];





stopwatch.Start();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 1
static int ProcessInstruction(string instruction) {
  string stripped = instruction.Trim('?');
  int nDistinctChars = stripped.Where(ch => ch != '?').Distinct().Count();

  if (nDistinctChars < 2) return 1;
  if (nDistinctChars == stripped.Length) return nDistinctChars;

  for (int len = nDistinctChars; len < stripped.Length; ++ len) {
    bool bGood = true;

    for (int k = 0; k < len && bGood; ++k) {
      char ch = '?';

      for (int t = k; t < stripped.Length; t += len) {
        char chNext = stripped[t];

        if (chNext == '?') continue;
        if (ch != '?' && ch != chNext) {
          bGood = false;
          break;
        }
        ch = chNext;
      }
    }

    if (bGood) return len;
  }

  return stripped.Length;
}

int nTotalInstructions = instructions.Sum(ProcessInstruction);
// Part 1
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиПрвДел(stopwatch.ElapsedMilliseconds, nTotalInstructions);





stopwatch.Restart();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 2
nTotalInstructions = ProcessInstruction(String.Concat(instructions));
// Part 2
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиВторДел(stopwatch.ElapsedMilliseconds, nTotalInstructions);





PrintHelper.ПечатиЕлкаЗаКрај();
