using ModernATM.Contracts;

namespace ModernATM.Hardware;

public class ConsoleKeypad : IKeypad
{
  public int GetIntegerInput()
  {
    var input = Console.ReadLine();
    return int.TryParse(input, out int result) ? result : 0;
  }

  public decimal GetDecimalInput()
  {
    var input = Console.ReadLine();
    return decimal.TryParse(input, out decimal result) ? result : 0m;
  }
}