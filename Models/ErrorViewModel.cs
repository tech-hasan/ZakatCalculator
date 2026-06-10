namespace ZakatCalculator.Models;

/// <summary>
/// Carries an optional request id to the error page so problems can be traced
/// in the logs. This is the standard model the default MVC template uses.
/// </summary>
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}