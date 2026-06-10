using System.ComponentModel.DataAnnotations;

namespace ZakatCalculator.Models;

/// <summary>
/// The data the user types into the form.
/// Every money field is a NULLABLE decimal (decimal?) so an empty box stays
/// EMPTY instead of showing a "0" the user has to delete. A blank box simply
/// means "0" — the user is never forced to fill every field.
/// We use decimal (not double/float) so money math stays exact.
/// </summary>
public class ZakatCalculatorModel : IValidatableObject
{
    // A single, reusable message for "no negative numbers allowed" rules.
    private const string NonNegativeMessage = "Please enter 0 or a positive amount.";

    // Upper bound for Range checks (1 trillion BDT is plenty).
    private const double MaxAmount = 1_000_000_000_000d;

    // ---------------------------------------------------------------------
    // 1) CASH ASSETS
    // ---------------------------------------------------------------------

    [Display(Name = "Cash at Home")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? CashAtHome { get; set; }

    [Display(Name = "Bank Balance")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? BankBalance { get; set; }

    [Display(Name = "Mobile Banking Balance")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? MobileBankingBalance { get; set; }

    [Display(Name = "Digital Wallet Balance")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? DigitalWalletBalance { get; set; }

    // ---------------------------------------------------------------------
    // 2) PRECIOUS METALS
    //    Weight can be entered in grams or tola; price is always per gram.
    // ---------------------------------------------------------------------

    [Display(Name = "Gold Weight")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? GoldWeight { get; set; }

    [Display(Name = "Gold Weight Unit")]
    public WeightUnit GoldWeightUnit { get; set; } = WeightUnit.Gram;

    [Display(Name = "Gold Price per Gram")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? GoldPricePerGram { get; set; }

    [Display(Name = "Silver Weight")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? SilverWeight { get; set; }

    [Display(Name = "Silver Weight Unit")]
    public WeightUnit SilverWeightUnit { get; set; } = WeightUnit.Gram;

    [Display(Name = "Silver Price per Gram")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? SilverPricePerGram { get; set; }

    // ---------------------------------------------------------------------
    // 3) INVESTMENTS
    // ---------------------------------------------------------------------

    [Display(Name = "Shares / Stocks Value")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? SharesValue { get; set; }

    [Display(Name = "Cryptocurrency Value")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? CryptocurrencyValue { get; set; }

    [Display(Name = "Other Investments")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? OtherInvestments { get; set; }

    // ---------------------------------------------------------------------
    // 4) BUSINESS ASSETS
    // ---------------------------------------------------------------------

    [Display(Name = "Inventory Value")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? InventoryValue { get; set; }

    [Display(Name = "Business Cash")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? BusinessCash { get; set; }

    [Display(Name = "Receivables (money owed to you)")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? Receivables { get; set; }

    // ---------------------------------------------------------------------
    // 5) LIABILITIES (debts you must pay soon)
    // ---------------------------------------------------------------------

    [Display(Name = "Short-Term Loans")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? ShortTermLoans { get; set; }

    [Display(Name = "Credit Card Debt")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? CreditCardDebt { get; set; }

    [Display(Name = "Pending Bills")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? PendingBills { get; set; }

    [Display(Name = "Other Immediate Liabilities")]
    [Range(0, MaxAmount, ErrorMessage = NonNegativeMessage)]
    public decimal? OtherLiabilities { get; set; }

    // ---------------------------------------------------------------------
    // 6) NISAB STANDARD SELECTION
    // ---------------------------------------------------------------------

    [Display(Name = "Nisab Standard")]
    [Required(ErrorMessage = "Please choose a Nisab standard.")]
    public NisabStandard SelectedNisabStandard { get; set; } = NisabStandard.Silver;

    /// <summary>
    /// Custom rule: we need the price of the CHOSEN metal to calculate its Nisab,
    /// even if the user owns none of that metal. This is the ONLY field that is
    /// truly required — every other box may be left blank (it counts as 0).
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SelectedNisabStandard == NisabStandard.Gold && (GoldPricePerGram ?? 0) <= 0)
        {
            yield return new ValidationResult(
                "Enter the gold price per gram to calculate the Gold Nisab.",
                new[] { nameof(GoldPricePerGram) });
        }

        if (SelectedNisabStandard == NisabStandard.Silver && (SilverPricePerGram ?? 0) <= 0)
        {
            yield return new ValidationResult(
                "Enter the silver price per gram to calculate the Silver Nisab.",
                new[] { nameof(SilverPricePerGram) });
        }
    }
}