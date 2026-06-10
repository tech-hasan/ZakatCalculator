namespace ZakatCalculator.Models;

/// <summary>
/// The two standards a user can choose to measure the Nisab (the minimum
/// amount of wealth that makes Zakat obligatory).
/// Silver gives a LOWER threshold, so more people become liable to pay —
/// many scholars recommend it because it benefits more recipients.
/// </summary>
public enum NisabStandard
{
    Gold,
    Silver
}