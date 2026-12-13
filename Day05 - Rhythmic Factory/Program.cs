// Day 05 - Rhythmic Factory
using Helpers;
using System.Diagnostics;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Stopwatch stopwatch = new();
PrintHelper.ПечатиНаслов(5, "Rhythmic Factory");

string fileName = Path.Combine(Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName, "input.txt");





// Read the input
List<string> buttonStrings = [.. File.ReadAllText(fileName).Split(" ", StringSplitOptions.TrimEntries)];





stopwatch.Start();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 1
List<Button> buttons = [.. buttonStrings.Select(str => new Button(str))];

HashSet<MicrowaveDisplay> set1 = [new()], set2 = [];
for (int step = 1; step < 4; ++step) {
  foreach (var display in set1)
    foreach (var button in buttons)
      set2.Add(display.ButtonPress(button));
  set1.UnionWith(set2);
  set2 = [];
}
int nSum = set1.Sum(display => display.IntVal);
// Part 1
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиПрвДел(stopwatch.ElapsedMilliseconds, nSum);





stopwatch.Restart();
////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Part 2
(set1, set2) = ([new()], []);
while (true) {
  foreach (var display in set1)
    foreach (var button in buttons)
      set2.Add(display.ButtonPressLimited(button));
  
  int nCountBefore = set1.Count;
  set1.UnionWith(set2);
  set2 = [];
  int nCountAfter = set1.Count;

  if (nCountBefore == nCountAfter) break;
}

nSum = set1.Sum(display => display.IntVal);
// Part 2
////////////////////////////////////////////////////////////////////////////////////////////////////////////
stopwatch.Stop();

PrintHelper.ПечатиВторДел(stopwatch.ElapsedMilliseconds, nSum);





PrintHelper.ПечатиЕлкаЗаКрај();





// Types
enum ButtonType {
  Numeral,
  Multiply,
  Divide,
  Transform,
  Octal,
  Backspace,
}

readonly struct Button {
  public readonly ButtonType Type { get; }
  public readonly int OperandA { get; } = 0;
  public readonly int OperandB { get; } = 0;

  public Button(string s) {
    switch (s[1..^1]) {
      case string sx when sx[0] == '*':
        Type = ButtonType.Multiply;
        OperandA = Int32.Parse(sx[1..]);
        break;

      case string sx when sx[0] == '/':
        Type = ButtonType.Divide;
        OperandA = Int32.Parse(sx[1..]);
        break;

      case string sx when sx.Contains("->"):
        Type = ButtonType.Transform;
        int[] parts = [.. sx.Split("->").Select(Int32.Parse)];
        (OperandA, OperandB) = (parts[0], parts[1]);
        break;

      case "oct":
        Type = ButtonType.Octal;
        break;

      case "bksp":
        Type = ButtonType.Backspace;
        break;

      case string sx: // Default
        Type = ButtonType.Numeral;
        OperandA = Int32.Parse(sx);
        break;
    }
  }
}

[DebuggerDisplay("{IntVal}")]
class MicrowaveDisplay {
  public string StrVal { get; private set; }
  public int IntVal { get; private set; }

  public MicrowaveDisplay() => (StrVal, IntVal) = ("0", 0);
  public MicrowaveDisplay(string strVal) => (StrVal, IntVal) = (strVal, Int32.Parse(strVal));
  public MicrowaveDisplay(int intVal) => (StrVal, IntVal) = (intVal.ToString(), intVal);

  private string Octal() {
    if (IntVal == 0) return "0";
    
    (int n, string result) = (IntVal, "");
    while (n > 0) {
      result = (n % 8) + result;
      n /= 8;
    }

    return result;
  }

  public static bool operator ==(MicrowaveDisplay lhs, MicrowaveDisplay rhs) => lhs.IntVal == rhs.IntVal;
  public static bool operator !=(MicrowaveDisplay lhs, MicrowaveDisplay rhs) => lhs.IntVal != rhs.IntVal;

  public override bool Equals(object obj) => obj is MicrowaveDisplay other && IntVal == other.IntVal;
  public override int GetHashCode() => IntVal.GetHashCode();

  public MicrowaveDisplay ButtonPress(Button btn) {
    return btn.Type switch {
      ButtonType.Numeral    => new(StrVal == "0" ? btn.OperandA.ToString() : StrVal + btn.OperandA.ToString()),
      ButtonType.Multiply   => new(IntVal * btn.OperandA),
      ButtonType.Divide     => new(IntVal / btn.OperandA),
      ButtonType.Transform  => new(StrVal.Replace(btn.OperandA.ToString(), btn.OperandB.ToString())),
      ButtonType.Octal      => new(Octal()),
      ButtonType.Backspace  => new(StrVal.Length == 1 ? "0" : StrVal[..^1]),
      _                     => throw new($"Invalid ButtonType: {btn.Type}"),
    };
  }

  public MicrowaveDisplay ButtonPressLimited(Button btn) {
    return btn.Type switch {
      ButtonType.Numeral    => (StrVal == "0" || StrVal.Length > 3) ? this : new(StrVal + btn.OperandA.ToString()),
      ButtonType.Multiply   => IntVal * btn.OperandA is var tmp && tmp > 9999 ? this : new(tmp),
      ButtonType.Divide     => new(IntVal / btn.OperandA),
      ButtonType.Transform  => new(StrVal.Replace(btn.OperandA.ToString(), btn.OperandB.ToString())),
      ButtonType.Octal      => (Octal() is var tmp && tmp.Length > 4) ? this : new(tmp),
      ButtonType.Backspace  => new(StrVal.Length == 1 ? "0" : StrVal[..^1]),
      _                     => throw new($"Invalid ButtonType: {btn.Type}"),
    };
  }
}
