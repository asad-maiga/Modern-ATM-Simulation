namespace ModernATM.Models;

public class Account
{
  public int AccountNumber { get; }
  private int Pin { get; }
  public decimal AvailableBalance { get; private set; }
  public decimal TotalBalance { get; private set; }

  public Account(int accNum, int pin, decimal avail, decimal total)
  {
    AccountNumber = accNum;
    Pin = pin;
    AvailableBalance = avail;
    TotalBalance = total;
  }

  public bool VerifyPin(int inputPin) => Pin == inputPin;

  public void Credit(decimal amount) => TotalBalance += amount;

  public void Debit(decimal amount)
  {
    AvailableBalance -= amount;
    TotalBalance -= amount;
  }
}