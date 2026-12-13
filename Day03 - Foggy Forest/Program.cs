// Day 03 - Foggy Forest
using Helpers;
using System.Diagnostics;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Stopwatch stopwatch = new();
PrintHelper.ПечатиНаслов(3, "Foggy Forest");

string fileName = Path.Combine(Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName, "input.txt");





// Read the input
List<string> forrest = [.. File.ReadAllLines(fileName)];





stopwatch.Start();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 1
int nSquareCount = 0;
for (int row = 0; row < forrest.Count - 1; ++row)
  for (int col = 0; col < forrest[row].Length - 1; ++col)
    if (forrest[row][col] == '#') {
      int maxGo = Math.Min(forrest[row].Length - col, forrest.Count - row);
      for (int inc = 1; inc < maxGo; ++inc) {
        var (col1, row1) = (col + inc, row + inc);
        if (forrest[row][col1] == '#' && forrest[row1][col] == '#' && forrest[row1][col1] == '#')
          nSquareCount++;
      }
    }
// Part 1
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиПрвДел(stopwatch.ElapsedMilliseconds, nSquareCount);





stopwatch.Restart();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 2
nSquareCount = 0;
for (int row = 0; row < forrest.Count - 1; ++row)
  for (int col = 0; col < forrest[row].Length - 1; ++col)
    if (forrest[row][col] == '#') {
      for (int col1 = col + 1; col1 < forrest[row].Length; ++col1) {
        int nMaxR1 = Math.Min(forrest.Count, row + col1 + 1);
        for (int row1 = row; row1 < nMaxR1; ++row1)
          if (forrest[row1][col1] == '#') {
            var (dc, dr) = (col1 - col, row1 - row);
            var (row2, col2) = (row1 + dc, col1 - dr);
            if (row2 >= 0 && row2 < forrest.Count && col2 >= 0 && col2 < forrest[row2].Length && forrest[row2][col2] == '#') {
              var (row3, col3) = (row2 - dr, col2 - dc);
              if (row3 >= 0 && row3 < forrest.Count && col3 >= 0 && col3 < forrest[row3].Length && forrest[row3][col3] == '#') {
                nSquareCount++;
                // DebugWatcher(row, col, row1, col1, row2, col2, row3, col3);
              }
            }
          }
      }
    }
// Part 2
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиВторДел(stopwatch.ElapsedMilliseconds, nSquareCount);





PrintHelper.ПечатиЕлкаЗаКрај();





#pragma warning disable
void DebugWatcher(int row, int col, int row1, int col1, int row2, int col2, int row3, int col3) {
  List<char[]> clone = [.. forrest.Select(str => str.ToCharArray())];
  clone[row][col] = 'O';
  clone[row1][col1] = 'O';
  clone[row2][col2] = 'O';
  clone[row3][col3] = 'O';

  string result = string.Join("\n", clone.Select(chars => new string(chars)));
  int breakpoint_line = 0;
}
#pragma warning restore