using ModernATM.Contracts;
using ModernATM.Models;

namespace ModernATM.Transactions;

public class BalanceInquiry : ITransaction
{
  private readonly Account _account;
  private readonly IScreen _screen;

  public BalanceInquiry(Account account, IScreen screen)
  {
    _account = account;
    _screen = screen;
  }

  public void Execute()
  {
    _screen.ShowLine("\n=== Balance Information ===");
    _screen.ShowMessage("Available Balance: ");
    _screen.ShowDollar(_account.AvailableBalance);
    _screen.ShowLine();
    _screen.ShowMessage("Total Balance:     ");
    _screen.ShowDollar(_account.TotalBalance);
    _screen.ShowLine("\n===========================");
  }
}