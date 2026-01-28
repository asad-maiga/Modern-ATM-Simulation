namespace ModernATM.Hardware;

public class DepositSlot
{
  /// <summary>
  /// Simulates the hardware sensor detecting an envelope insertion.
  /// In a real ATM, this would wait for a hardware signal.
  /// </summary>
  public bool IsEnvelopeReceived()
  {
    // For simulation purposes, we assume the user always inserts the envelope correctly.
    return true;
  }
}