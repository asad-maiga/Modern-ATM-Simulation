// Program.cs
using ModernATM.Core;

namespace ModernATM;

class Program
{
  static void Main(string[] args)
  {
    // 1. Instantiate the system
    ATM atm = new ATM();

    // 2. Start the system
    atm.Run();
  }
}