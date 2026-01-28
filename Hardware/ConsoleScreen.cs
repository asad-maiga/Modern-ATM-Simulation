using ModernATM.Contracts;

namespace ModernATM.Hardware;

public class ConsoleScreen : IScreen
{
  public void ShowMessage(string message) => Console.Write(message);
  public void ShowLine(string message = "") => Console.WriteLine(message);
  public void ShowDollar(decimal amount) => Console.Write($"{amount:C}");
  public void Clear() => Console.Clear();
}