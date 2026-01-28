using ModernATM.Contracts;
using ModernATM.Hardware;
using ModernATM.Models;

namespace ModernATM.Transactions;

public class Deposit : ITransaction
{
  private readonly Account _account;
  private readonly IScreen _screen;
  private readonly IKeypad _keypad;
  private readonly DepositSlot _depositSlot;
  private const int CANCELED = 0;

  public Deposit(Account account, IScreen screen, IKeypad keypad, DepositSlot depositSlot)
  {
    _account = account;
    _screen = screen;
    _keypad = keypad;
    _depositSlot = depositSlot;
  }

  public void Execute()
  {
    _screen.ShowMessage("\nPlease enter deposit amount in CENTS (or 0 to cancel): ");
    int input = _keypad.GetIntegerInput();

    if (input == CANCELED)
    {
      _screen.ShowLine("Transaction canceled.");
      return;
    }

    // Convert cents to dollars (e.g., 100 cents = $1.00)
    decimal amount = input / 100.00m;

    _screen.ShowLine($"Please insert a deposit envelope containing {_account.AccountNumber} inside.");
    _screen.ShowMessage("Waiting for envelope... ");

    // Simulate hardware delay
    Thread.Sleep(1000);

    bool envelopeReceived = _depositSlot.IsEnvelopeReceived();

    if (envelopeReceived)
    {
      _screen.ShowLine("Received!");
      _screen.ShowLine("Your envelope has been accepted.");
      _screen.ShowLine("NOTE: The money will not be available until verified.");

      // Credit the account
      _account.Credit(amount);

      _screen.ShowMessage("New Total Balance: ");
      _screen.ShowDollar(_account.TotalBalance);
      _screen.ShowLine();
    }
    else
    {
      _screen.ShowLine("\nError: No envelope detected. Transaction canceled.");
    }
  }
}