namespace ZakatCalculator.Models;

/// <summary>
/// The RESULT of the calculation. A "ViewModel" is a class shaped specifically
/// for what a view needs to display — it carries finished numbers, not raw input.
/// All amounts are in Bangladeshi Taka (BDT, ৳).
/// </summary>
public class ZakatResultViewModel
{
    // --- Asset breakdown (handy to show the user how the total was built) ---
    public decimal CashTotal { get; set; }
    public decimal GoldValue { get; set; }
    public decimal SilverValue { get; set; }
    public decimal InvestmentsTotal { get; set; }
    public decimal BusinessTotal { get; set; }

    // --- Headline figures ---
    public decimal TotalAssets { get; set; }
    public decimal TotalLiabilities { get; set; }
    public decimal NetWealth { get; set; }

    // --- Nisab details ---
    public NisabStandard SelectedNisabStandard { get; set; }

    /// <summary>The Nisab weight threshold in grams (87.48 gold / 612.36 silver).</summary>
    public decimal NisabThresholdGrams { get; set; }

    /// <summary>The same threshold expressed in tola (7.5 gold / 52.5 silver).</summary>
    public decimal NisabThresholdTola { get; set; }

    /// <summary>The Nisab value in money: threshold grams × price per gram.</summary>
    public decimal NisabValue { get; set; }

    // --- Final outcome ---
    public bool IsZakatObligatory { get; set; }

    /// <summary>2.5% of net wealth when obligatory; otherwise 0.</summary>
    public decimal ZakatAmount { get; set; }

    /// <summary>A friendly message explaining the outcome.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>The Zakat rate used, exposed for display (0.025 = 2.5%).</summary>
    public decimal ZakatRate { get; set; }
}