using ZakatCalculator.Models;

namespace ZakatCalculator.Services;

/// <summary>
/// The real implementation of the Zakat calculation. ALL the math lives here.
/// Because the input fields are now nullable (a blank box = "not entered"),
/// we treat any blank as 0 using the small V() helper below.
/// </summary>
public class ZakatCalculatorService : IZakatCalculatorService
{
    // --- Fixed constants used by the calculation (decimal for exact money) ---

    /// <summary>Gold Nisab threshold = 87.48 grams (≈ 7.5 tola).</summary>
    private const decimal GoldNisabGrams = 87.48m;

    /// <summary>Silver Nisab threshold = 612.36 grams (≈ 52.5 tola).</summary>
    private const decimal SilverNisabGrams = 612.36m;

    /// <summary>The same thresholds expressed in tola, for display.</summary>
    private const decimal GoldNisabTola = 7.5m;
    private const decimal SilverNisabTola = 52.5m;

    /// <summary>1 tola = 11.6638 grams.</summary>
    private const decimal GramsPerTola = 11.6638m;

    /// <summary>Zakat is 2.5% of zakatable net wealth.</summary>
    private const decimal ZakatRate = 0.025m;

    public ZakatResultViewModel Calculate(ZakatCalculatorModel input)
    {
        // 1) Convert metal weights to grams, then to money value.
        //    V(...) turns a blank (null) box into 0.
        decimal goldGrams = ToGrams(V(input.GoldWeight), input.GoldWeightUnit);
        decimal silverGrams = ToGrams(V(input.SilverWeight), input.SilverWeightUnit);

        decimal goldValue = goldGrams * V(input.GoldPricePerGram);
        decimal silverValue = silverGrams * V(input.SilverPricePerGram);

        // 2) Sum each asset group.
        decimal cashTotal =
            V(input.CashAtHome) +
            V(input.BankBalance) +
            V(input.MobileBankingBalance) +
            V(input.DigitalWalletBalance);

        decimal investmentsTotal =
            V(input.SharesValue) +
            V(input.CryptocurrencyValue) +
            V(input.OtherInvestments);

        decimal businessTotal =
            V(input.InventoryValue) +
            V(input.BusinessCash) +
            V(input.Receivables);

        // 3) Total assets and total liabilities.
        decimal totalAssets =
            cashTotal + goldValue + silverValue + investmentsTotal + businessTotal;

        decimal totalLiabilities =
            V(input.ShortTermLoans) +
            V(input.CreditCardDebt) +
            V(input.PendingBills) +
            V(input.OtherLiabilities);

        // 4) Net wealth = assets - liabilities.
        decimal netWealth = totalAssets - totalLiabilities;

        // 5) Work out the Nisab value for the chosen standard.
        bool useGold = input.SelectedNisabStandard == NisabStandard.Gold;

        decimal nisabGrams = useGold ? GoldNisabGrams : SilverNisabGrams;
        decimal nisabTola = useGold ? GoldNisabTola : SilverNisabTola;
        decimal pricePerGram = useGold ? V(input.GoldPricePerGram) : V(input.SilverPricePerGram);
        decimal nisabValue = nisabGrams * pricePerGram;

        // 6) Compare net wealth with the Nisab and decide the outcome.
        bool isObligatory = netWealth >= nisabValue && nisabValue > 0;

        decimal zakatAmount = isObligatory
            ? Round(netWealth * ZakatRate)
            : 0m;

        string message = isObligatory
            ? "Your net wealth has reached the Nisab. Zakat is obligatory at 2.5%."
            : "Your wealth is below Nisab. Zakat is not obligatory.";

        // 7) Build and return the result, rounding money to 2 decimal places.
        return new ZakatResultViewModel
        {
            CashTotal = Round(cashTotal),
            GoldValue = Round(goldValue),
            SilverValue = Round(silverValue),
            InvestmentsTotal = Round(investmentsTotal),
            BusinessTotal = Round(businessTotal),

            TotalAssets = Round(totalAssets),
            TotalLiabilities = Round(totalLiabilities),
            NetWealth = Round(netWealth),

            SelectedNisabStandard = input.SelectedNisabStandard,
            NisabThresholdGrams = nisabGrams,
            NisabThresholdTola = nisabTola,
            NisabValue = Round(nisabValue),

            IsZakatObligatory = isObligatory,
            ZakatAmount = zakatAmount,
            Message = message,
            ZakatRate = ZakatRate
        };
    }

    /// <summary>Turns a nullable (possibly blank) value into a plain number; blank = 0.</summary>
    private static decimal V(decimal? value) => value ?? 0m;

    /// <summary>Convert a weight to grams based on the chosen unit.</summary>
    private static decimal ToGrams(decimal weight, WeightUnit unit) =>
        unit == WeightUnit.Tola ? weight * GramsPerTola : weight;

    /// <summary>Round money to 2 decimal places.</summary>
    private static decimal Round(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}