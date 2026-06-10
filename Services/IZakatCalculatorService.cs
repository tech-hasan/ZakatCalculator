using ZakatCalculator.Models;

namespace ZakatCalculator.Services;

/// <summary>
/// The contract for our Zakat calculation logic.
/// Coding to an interface (not a concrete class) is a clean-architecture
/// principle: the controller depends on this abstraction, and the real
/// implementation is supplied by Dependency Injection in Program.cs.
/// </summary>
public interface IZakatCalculatorService
{
    /// <summary>
    /// Takes validated user input and returns the finished result.
    /// </summary>
    ZakatResultViewModel Calculate(ZakatCalculatorModel input);
}