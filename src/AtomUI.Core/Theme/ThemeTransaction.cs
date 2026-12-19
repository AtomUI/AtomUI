using AtomUI.Theme.Compilation;
using AtomUI.Theme.Resources;

namespace AtomUI.Theme;

internal delegate ValueTask<ThemeTransactionPreparation> ThemePrepareDelegate(
    ThemeRequest request,
    ThemeSnapshot? currentSnapshot,
    CancellationToken cancellationToken);

internal enum ThemeTransactionPhase : byte
{
    Capture,
    Prepare,
    CommitCore,
    Publish,
    Complete
}

internal sealed class ThemeTransactionPreparation
{
    private ThemeTransactionPreparation(
        ThemeSnapshot? snapshot,
        ThemeSnapshotCacheKey snapshotKey,
        IReadOnlyList<ThemeDiagnostic> diagnostics,
        Exception? exception)
    {
        Snapshot    = snapshot;
        SnapshotKey = snapshotKey;
        Diagnostics = Array.AsReadOnly(diagnostics.ToArray());
        Exception   = exception;
    }

    internal ThemeSnapshot? Snapshot { get; }
    internal ThemeSnapshotCacheKey SnapshotKey { get; }
    internal IReadOnlyList<ThemeDiagnostic> Diagnostics { get; }
    internal Exception? Exception { get; }
    internal bool Success => Snapshot is not null && Exception is null &&
                             Diagnostics.All(static diagnostic =>
                                 diagnostic.Severity != ThemeDiagnosticSeverity.Error);

    internal static ThemeTransactionPreparation Succeeded(
        ThemeSnapshot snapshot,
        ThemeSnapshotCacheKey snapshotKey,
        IReadOnlyList<ThemeDiagnostic>? diagnostics = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return new ThemeTransactionPreparation(
            snapshot,
            snapshotKey,
            diagnostics ?? Array.Empty<ThemeDiagnostic>(),
            null);
    }

    internal static ThemeTransactionPreparation Failed(
        IReadOnlyList<ThemeDiagnostic> diagnostics,
        Exception? exception = null)
    {
        ArgumentNullException.ThrowIfNull(diagnostics);
        return new ThemeTransactionPreparation(
            null,
            default,
            diagnostics,
            exception);
    }
}

internal sealed record ThemeSelectionUpdate(ThemeSelection Selection, ThemeRequest? Light, ThemeRequest? Dark);

internal sealed class ThemeTransaction
{
    private readonly TaskCompletionSource<ThemeTransitionResult> _completion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal ThemeTransaction(
        long transitionId,
        long generation,
        ThemeRequest request,
        ThemeRequestCacheKey requestKey)
    {
        TransitionId = transitionId;
        Generation   = generation;
        Request      = request;
        RequestKey   = requestKey;
        Phase        = ThemeTransactionPhase.Capture;
    }

    internal long TransitionId { get; }
    internal long Generation { get; }
    internal ThemeRequest Request { get; }
    internal ThemeRequestCacheKey RequestKey { get; }
    internal ThemeSelectionUpdate? SelectionUpdate { get; set; }
    internal ThemeTransactionPhase Phase { get; set; }
    internal ThemeTransactionPreparation? Preparation { get; set; }
    internal ThemeState? PreparedState { get; set; }
    internal ThemeTokenResourceProvider? PreparedResourceProvider { get; set; }
    internal ThemeContext? PreparedRootContext { get; set; }
    internal ThemeScopeCapture? ScopeCapture { get; set; }
    internal IReadOnlyList<ThemeScopeStagedSnapshot> PreparedScopes { get; set; } =
        Array.Empty<ThemeScopeStagedSnapshot>();
    internal bool AddsResourceProvider { get; set; }
    internal IReadOnlyList<ThemeCompositionProtection.Prepared>? CompositionHolds { get; set; }
    internal Task<ThemeTransitionResult> Completion => _completion.Task;

    internal void Complete(ThemeTransitionResult result)
    {
        Phase = ThemeTransactionPhase.Complete;
        _completion.TrySetResult(result);
    }
}

internal sealed record ThemeScopeStagedSnapshot(
    ThemeScopeStamp Stamp,
    ThemeContext Context,
    ThemeSnapshot Snapshot);

internal sealed class ThemeScopeUpdateResult
{
    private ThemeScopeUpdateResult(
        long transitionId,
        ThemeTransitionStatus status,
        ThemeRequest request,
        ThemeState state,
        IReadOnlyList<ThemeDiagnostic> diagnostics,
        IReadOnlyList<ThemeDiagnostic> publishDiagnostics,
        Exception? exception)
    {
        TransitionId       = transitionId;
        Status             = status;
        Request            = request;
        State              = state;
        Diagnostics        = diagnostics;
        PublishDiagnostics = publishDiagnostics;
        Exception          = exception;
    }

    internal long TransitionId { get; }
    internal ThemeTransitionStatus Status { get; }
    internal bool Success => Status == ThemeTransitionStatus.Committed;
    internal ThemeRequest Request { get; }
    internal ThemeState State { get; }
    internal IReadOnlyList<ThemeDiagnostic> Diagnostics { get; }
    internal IReadOnlyList<ThemeDiagnostic> PublishDiagnostics { get; }
    internal Exception? Exception { get; }

    internal ThemeScopeUpdateResult WithPublishDiagnostics(
        IReadOnlyList<ThemeDiagnostic> publishDiagnostics)
    {
        ArgumentNullException.ThrowIfNull(publishDiagnostics);
        if (publishDiagnostics.Count == 0)
        {
            return this;
        }

        return new ThemeScopeUpdateResult(
            TransitionId,
            Status,
            Request,
            State,
            Diagnostics,
            PublishDiagnostics.Concat(publishDiagnostics).ToArray(),
            Exception);
    }

    internal static ThemeScopeUpdateResult Succeeded(
        long transitionId,
        ThemeRequest request,
        ThemeState state,
        IReadOnlyList<ThemeDiagnostic>? publishDiagnostics = null)
    {
        return new ThemeScopeUpdateResult(
            transitionId,
            ThemeTransitionStatus.Committed,
            request,
            state,
            Array.Empty<ThemeDiagnostic>(),
            publishDiagnostics ?? Array.Empty<ThemeDiagnostic>(),
            null);
    }

    internal static ThemeScopeUpdateResult Failed(
        long transitionId,
        ThemeRequest request,
        ThemeState state,
        IReadOnlyList<ThemeDiagnostic> diagnostics,
        Exception? exception)
    {
        return new ThemeScopeUpdateResult(
            transitionId,
            ThemeTransitionStatus.Failed,
            request,
            state,
            diagnostics,
            Array.Empty<ThemeDiagnostic>(),
            exception);
    }

    internal static ThemeScopeUpdateResult NoOp(
        long transitionId,
        ThemeRequest request,
        ThemeState state)
    {
        return new ThemeScopeUpdateResult(
            transitionId,
            ThemeTransitionStatus.NoOp,
            request,
            state,
            Array.Empty<ThemeDiagnostic>(),
            Array.Empty<ThemeDiagnostic>(),
            null);
    }

    internal static ThemeScopeUpdateResult Superseded(
        long transitionId,
        ThemeRequest request,
        ThemeState state)
    {
        return new ThemeScopeUpdateResult(
            transitionId,
            ThemeTransitionStatus.Superseded,
            request,
            state,
            Array.Empty<ThemeDiagnostic>(),
            Array.Empty<ThemeDiagnostic>(),
            null);
    }
}

internal sealed record PendingThemeScopeUpdate(
    ThemeConfigProvider Provider,
    long RegistrationId,
    long ConfigRevision,
    Configuration.ThemeConfig Config);

internal sealed class ThemeRequestCacheKey : IEquatable<ThemeRequestCacheKey>
{
    private readonly string? _axes;
    private readonly KeyValuePair<string, string>[]? _tokens;
    private readonly KeyValuePair<string, string>[]? _languageTokens;
    private readonly ControlRequestCacheKey[]? _controls;
    private readonly int _hashCode;

    private ThemeRequestCacheKey(ThemeRequest request)
    {
        ThemeId = request.ThemeId;
        Reason  = request.Reason;
        if (request.Config is { } config)
        {
            Inherit         = config.Inherit;
            _axes           = string.Join("\u001f", config.Language, config.Style?.Id, config.Appearance?.ToString(),
                config.Density?.Id, config.Idiom?.Id);
            _tokens         = config.Tokens.OrderBy(static item => item.Key, StringComparer.Ordinal).ToArray();
            _languageTokens = config.LanguageTokens.OrderBy(static item => item.Key, StringComparer.Ordinal).ToArray();
            _controls       = config.Controls
                                    .OrderBy(static item => item.Key.Catalog, StringComparer.Ordinal)
                                    .ThenBy(static item => item.Key.Id, StringComparer.Ordinal)
                                    .Select(static item => new ControlRequestCacheKey(item.Key, item.Value))
                                    .ToArray();
        }
        _hashCode = ComputeHashCode();
    }

    internal string ThemeId { get; }
    internal ThemeTransitionReason Reason { get; }
    internal bool Inherit { get; }

    internal static ThemeRequestCacheKey Create(ThemeRequest request)
    {
        return new ThemeRequestCacheKey(request);
    }

    public bool Equals(ThemeRequestCacheKey? other)
    {
        return other is not null &&
               string.Equals(ThemeId, other.ThemeId, StringComparison.Ordinal) &&
               Reason == other.Reason &&
               Inherit == other.Inherit &&
               string.Equals(_axes, other._axes, StringComparison.Ordinal) &&
               NullableSequenceEqual(_tokens, other._tokens) &&
               NullableSequenceEqual(_languageTokens, other._languageTokens) &&
               NullableSequenceEqual(_controls, other._controls);
    }

    public override bool Equals(object? obj) => Equals(obj as ThemeRequestCacheKey);

    public override int GetHashCode() => _hashCode;

    private int ComputeHashCode()
    {
        var hash = new HashCode();
        hash.Add(ThemeId, StringComparer.Ordinal);
        hash.Add(Reason);
        hash.Add(Inherit);
        hash.Add(_axes, StringComparer.Ordinal);
        Add(ref hash, _tokens);
        Add(ref hash, _languageTokens);
        Add(ref hash, _controls);
        return hash.ToHashCode();
    }

    private static bool NullableSequenceEqual<T>(T[]? left, T[]? right)
    {
        return left is null
            ? right is null
            : right is not null && left.AsSpan().SequenceEqual(right);
    }

    private static void Add<T>(ref HashCode hash, T[]? values)
    {
        if (values is null)
        {
            hash.Add(-1);
            return;
        }
        hash.Add(values.Length);
        foreach (var value in values)
        {
            hash.Add(value);
        }
    }
}

internal sealed class ControlRequestCacheKey : IEquatable<ControlRequestCacheKey>
{
    private readonly KeyValuePair<string, string>[] _tokens;
    private readonly int _hashCode;

    internal ControlRequestCacheKey(
        Schema.ControlTokenIdentity identity,
        Configuration.ControlThemeConfig config)
    {
        Identity   = identity;
        Appearance = config.Appearance;
        Density    = config.Density;
        _tokens    = config.Tokens.OrderBy(static item => item.Key, StringComparer.Ordinal).ToArray();
        _hashCode  = ComputeHashCode();
    }

    internal Schema.ControlTokenIdentity Identity { get; }
    internal ThemeAppearance? Appearance { get; }
    internal Languages.DesignDensity? Density { get; }

    public bool Equals(ControlRequestCacheKey? other)
    {
        return other is not null &&
               Identity == other.Identity &&
               Appearance == other.Appearance &&
               Density == other.Density &&
               _tokens.AsSpan().SequenceEqual(other._tokens);
    }

    public override bool Equals(object? obj) => Equals(obj as ControlRequestCacheKey);

    public override int GetHashCode() => _hashCode;

    private int ComputeHashCode()
    {
        var hash = new HashCode();
        hash.Add(Identity);
        hash.Add(Appearance);
        hash.Add(Density);
        foreach (var token in _tokens)
        {
            hash.Add(token);
        }
        return hash.ToHashCode();
    }
}
