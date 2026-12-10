namespace AtomUI.Controls;

public abstract partial class AbstractFormItem
{
    private async Task<(FormValidateStatus Status, IList<string>? ErrorMessages, IList<string>? WarningMessages)> ExecuteValidatorsAsync(
        object? value, CancellationToken cancellationToken)
    {
        if (Validators is not { Count: > 0 } rules)
        {
            return (FormValidateStatus.Success, null, null);
        }

        var validators = rules.ToArray();
        var field = FieldName ?? string.Empty;
        var strategy = ValidateStrategy;
        FormValidateResult[]? parallelResults = null;
        if (strategy == FormValidateStrategy.Parallel)
        {
            var tasks = validators.Select(validator => validator.ValidateAsync(field, value, cancellationToken));
            parallelResults = await Task.WhenAll(tasks).WaitAsync(cancellationToken);
        }

        List<string>? errors = null;
        List<string>? warnings = null;
        for (var i = 0; i < validators.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var validator = validators[i];
            var result = parallelResults is not null ? parallelResults[i]
                : await validator.ValidateAsync(field, value, cancellationToken).WaitAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (result == FormValidateResult.Error)
            {
                (errors ??= []).Add(FormValidationMessages.Resolve(this, validator));
                if (strategy == FormValidateStrategy.StopWhenFirstFailed)
                {
                    break;
                }
            }
            else if (result == FormValidateResult.Warning)
            {
                (warnings ??= []).Add(FormValidationMessages.Resolve(this, validator));
            }
        }

        var status = errors is not null ? FormValidateStatus.Error :
            warnings is not null ? FormValidateStatus.Warning : FormValidateStatus.Success;
        return (status, errors, warnings);
    }
}
