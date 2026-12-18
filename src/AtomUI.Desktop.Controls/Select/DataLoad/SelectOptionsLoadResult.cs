using AtomUI.Controls;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Reports the outcome of an initial options load or asynchronous search through
/// <see cref="Select.OptionsLoaded" />.
/// </summary>
public class SelectOptionsLoadResult
{
    /// <summary>
    /// Whether the load succeeded, that is whether <see cref="StatusCode" /> is <see cref="RpcStatusCode.Success" />.
    /// </summary>
    public bool IsSuccess => StatusCode == RpcStatusCode.Success;
    /// <summary>
    /// The status of the load. A failure that the select recorded itself carries
    /// <see cref="RpcStatusCode.Timeout" />, <see cref="RpcStatusCode.Cancelled" /> or
    /// <see cref="RpcStatusCode.Unknown" />.
    /// </summary>
    public RpcStatusCode StatusCode { get; init; } = RpcStatusCode.Success;
    /// <summary>
    /// A message about a failed load that is meant for the user. For a failure that the select recorded itself,
    /// it is the message of the error.
    /// </summary>
    public string? UserFriendlyMessage { get; init; }
    /// <summary>
    /// The loaded options. The initial loader sets <see cref="Select.OptionsSource" />.
    /// A search supplies only the candidates for its query.
    /// </summary>
    public IReadOnlyList<ISelectOption>? Data { get; init; }
}