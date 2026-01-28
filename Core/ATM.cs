using ModernATM.Contracts;
using ModernATM.Hardware;
using ModernATM.Models;
using ModernATM.Services;
using ModernATM.Transactions;

namespace ModernATM.Core;

public class ATM
{
  private readonly BankService _bankService;
  private readonly IScreen _screen;
  private readonly IKeypad _keypad;
  private readonly CashDispenser _cashDispenser;
  private readonly DepositSlot _depositSlot; 

  private Account? _currentAccount;

  public ATM()
  {
    // Initialize dependencies
    _bankService = new BankService();
    _screen = new ConsoleScreen();
    _keypad = new ConsoleKeypad();
    _cashDispenser = new CashDispenser();
    _depositSlot = new DepositSlot(); 
  }

  public void Run()
  {
    while (true)
    {
      _screen.Clear();
      _screen.ShowLine("Welcome to Modern ATM");

      if (TryAuthenticate())
      {
        ProcessMenu();
      }
    }
  }

  private bool TryAuthenticate()
  {
    _screen.ShowMessage("Please enter Account Number: ");
    int acc = _keypad.GetIntegerInput();

    _screen.ShowMessage("Please enter PIN: ");
    int pin = _keypad.GetIntegerInput();

    _currentAccount = _bankService.Authenticate(acc, pin);

    if (_currentAccount != null) return true;

    _screen.ShowLine("\nInvalid credentials. Press Enter to try again.");
    Console.ReadLine();
    return false;
  }

  private void ProcessMenu()
  {
    bool userExited = false;
    while (!userExited)
    {
      ShowMenu();
      int choice = _keypad.GetIntegerInput();
      ITransaction? transaction = null;

      switch (choice)
      {
        case 1:
          transaction = new BalanceInquiry(_currentAccount!, _screen);
          break;
        case 2:
          transaction = new Withdrawal(_currentAccount!, _screen, _keypad, _cashDispenser);
          break;
        case 3:
          transaction = new Deposit(_currentAccount!, _screen, _keypad, _depositSlot);
          break;
        case 4:
          userExited = true;
          _screen.ShowLine("Goodbye!");
          Thread.Sleep(1000);
          break;
        default:
          _screen.ShowLine("Invalid option.");
          break;
      }

      // Execute the polymorphic transaction
      if (transaction != null)
      {
        transaction.Execute();
        _screen.ShowLine("\nPress Enter to continue...");
        Console.ReadLine();
      }
    }
  }

  private void ShowMenu()
  {
    _screen.Clear();
    _screen.ShowLine($"User: {_currentAccount?.AccountNumber}");
    _screen.ShowLine("1. Balance Inquiry");
    _screen.ShowLine("2. Withdrawal");
    _screen.ShowLine("3. Deposit");
    _screen.ShowLine("4. Exit");
    _screen.ShowMessage("Choose an option: ");
  }
}