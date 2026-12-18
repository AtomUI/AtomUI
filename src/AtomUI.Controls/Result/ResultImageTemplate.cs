using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace AtomUI.Controls.Commons;

/// <summary>
/// Default image shared by the design languages. Each build creates a distinct control.
/// </summary>
internal sealed class ResultImageTemplate : IDataTemplate
{
    public ResultStatus Status { get; set; }

    public bool Match(object? data) => data is ResultStatus status && status == Status;

    public Control? Build(object? data)
    {
        if (!Match(data))
        {
            return null;
        }
        return GetSource(Status) is { } source ? new Avalonia.Svg.Svg(new Uri("avares://AtomUI.Controls/")) { Source = source } : CreateIcon(Status);
    }

    internal static string? GetSource(ResultStatus status) => status switch
    {
        ResultStatus.ErrorCode403 => ResultIndicator.UnauthorizedImageSource(),
        ResultStatus.ErrorCode404 => ResultIndicator.NotFoundImageSource(),
        ResultStatus.ErrorCode500 => ResultIndicator.ServerErrorImageSource(),
        _                         => null
    };

    internal static Control? CreateIcon(ResultStatus status) => status switch
    {
        ResultStatus.Info    => new ExclamationCircleFilled(),
        ResultStatus.Success => new CheckCircleFilled(),
        ResultStatus.Warning => new WarningFilled(),
        ResultStatus.Error   => new CloseCircleFilled(),
        ResultStatus.Waiting => new ClockCircleFilled(),
        _                    => null
    };
}
