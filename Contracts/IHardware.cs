namespace ModernATM.Contracts;

public interface IScreen
{
  void ShowMessage(string message);
  void ShowLine(string message = "");
  void ShowDollar(decimal amount);
  void Clear();
}

public interface IKeypad
{
  int GetIntegerInput();
  decimal GetDecimalInput();
}