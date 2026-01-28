namespace ModernATM.Hardware;

public class CashDispenser
{
  private int _billCount = 500; // Start with 500 $20 bills

  public bool HasSufficientCash(decimal amount)
  {
    int billsNeeded = (int)(amount / 20);
    return _billCount >= billsNeeded;
  }

  public void Dispense(decimal amount)
  {
    int billsNeeded = (int)(amount / 20);
    _billCount -= billsNeeded;
  }
}