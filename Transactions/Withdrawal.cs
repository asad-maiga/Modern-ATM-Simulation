using ModernATM.Contracts;
using ModernATM.Hardware;
using ModernATM.Models;

namespace ModernATM.Transactions;

public class Withdrawal : ITransaction
{
  private readonly Account _account;
  private readonly IScreen _screen;
  private readonly IKeypad _keypad;
  private readonly CashDispenser _dispenser;
  private const int CANCELED = 0;

  public Withdrawal(Account account, IScreen screen, IKeypad keypad, CashDispenser dispenser)
  {
    _account = account;
    _screen = screen;
    _keypad = keypad;
    _dispenser = dispenser;
  }

  public void Execute()
  {
    _screen.ShowLine("\nEnter withdrawal amount (multiples of $20) or 0 to cancel:");
    int amount = _keypad.GetIntegerInput();

    if (amount == CANCELED) return;

    if (amount % 20 != 0)
    {
      _screen.ShowLine("Error: Amount must be a multiple of $20.");
      return;
    }

    if (amount > _account.AvailableBalance)
    {
      _screen.ShowLine("Error: Insufficient funds in account.");
      return;
    }

    if (!_dispenser.HasSufficientCash(amount))
    {
      _screen.ShowLine("Error: ATM does not have enough cash.");
      return;
    }

    // Execute Transaction
    _account.Debit(amount);
    _dispenser.Dispense(amount);
    _screen.ShowLine($"Success! Please take your ${amount}.");
  }
}