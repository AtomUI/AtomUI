namespace AtomUI.Controls;

/// <summary>
/// Reports the same result for every value, optionally after a delay.
/// </summary>
public class FormAssertValidator : IFormValidator
{
    /// <summary>
    /// Gets or sets the result returned for every value. The default is <see cref="FormValidateResult.Error" />.
    /// </summary>
    public FormValidateResult Result { get; set; } = FormValidateResult.Error;

    /// <inheritdoc />
    public string? Message { get; set; }

    /// <summary>
    /// Gets or sets the time to wait before returning the result. The default is <see cref="TimeSpan.Zero" />.
    /// </summary>
    public TimeSpan Delay { get; set; }

    /// <inheritdoc />
    public async Task<FormValidateResult> ValidateAsync(string fieldName, object? value, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (Delay != TimeSpan.Zero)
        {
            await Task.Delay(Delay, cancellationToken);
        }
        return Result;
    }
}