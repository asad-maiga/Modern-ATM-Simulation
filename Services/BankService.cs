using ModernATM.Models;

namespace ModernATM.Services;

public class BankService
{
  private readonly List<Account> _accounts;

  public BankService()
  {
    // In a real application, accounts would be stored in a database
    _accounts = new List<Account>
        {
            new Account(12345, 54321, 1000.00m, 1200.00m), 
            new Account(98765, 56789, 200.00m, 200.00m)    
        };
  }

  public Account? Authenticate(int accNum, int pin)
  {
    return _accounts.FirstOrDefault(a => a.AccountNumber == accNum && a.VerifyPin(pin));
  }
}