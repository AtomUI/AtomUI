using System.Collections;
using System.Collections.Specialized;
using System.Collections.ObjectModel;
using System.Reactive;
using AtomUI.Controls;
using ReactiveUI;

namespace AtomUIGallery.ShowCases.CheckBox;

/// <summary>
/// Owns the controlled, grouped and select-all examples on the CheckBox page.
/// </summary>
public class CheckBoxViewModel : ReactiveObject, IRoutableViewModel
{
    /// <summary>
    /// Route key used by the gallery navigation.
    /// </summary>
    public static EntityKey ID = "CheckBox";

    /// <inheritdoc />
    public IScreen HostScreen { get; }

    /// <inheritdoc />
    public string? UrlPathSegment => ID.ToString();

    private bool? _controlledCheckBoxCheckedStatus = true;

    /// <summary>
    /// Checked state of the controlled option. A null value displays the indeterminate mark.
    /// </summary>
    public bool? ControlledCheckBoxCheckedStatus
    {
        get => _controlledCheckBoxCheckedStatus;
        set
        {
            this.RaiseAndSetIfChanged(ref _controlledCheckBoxCheckedStatus, value);
            SetupCheckBtnText();
            SetupControlledCheckBoxText();
        }
    }

    private bool _controlledCheckBoxEnabledStatus = true;

    /// <summary>
    /// Whether the controlled option accepts user input.
    /// </summary>
    public bool ControlledCheckBoxEnabledStatus
    {
        get => _controlledCheckBoxEnabledStatus;
        set
        {
            this.RaiseAndSetIfChanged(ref _controlledCheckBoxEnabledStatus, value);
            SetupEnabledBtnText();
            SetupControlledCheckBoxText();
        }
    }

    private string? _checkStatusBtnText;

    /// <summary>
    /// Caption of the button that toggles the checked state.
    /// </summary>
    public string? CheckStatusBtnText
    {
        get => _checkStatusBtnText;
        set => this.RaiseAndSetIfChanged(ref _checkStatusBtnText, value);
    }

    private string? _enableStatusBtnText;

    /// <summary>
    /// Caption of the button that toggles availability.
    /// </summary>
    public string? EnableStatusBtnText
    {
        get => _enableStatusBtnText;
        set => this.RaiseAndSetIfChanged(ref _enableStatusBtnText, value);
    }

    private string? _controlledCheckBoxText;

    /// <summary>
    /// Localized label showing both the checked state and availability.
    /// </summary>
    public string? ControlledCheckBoxText
    {
        get => _controlledCheckBoxText;
        set => this.RaiseAndSetIfChanged(ref _controlledCheckBoxText, value);
    }

    // Derive the summary from the options. A command on each check box would briefly disable
    // the focused option during execution, interrupting keyboard navigation.
    /// <summary>
    /// True when all fruit are selected, false for none and null for a partial selection. Assign a Boolean to update all three options.
    /// </summary>
    public bool? CheckedAllStatus
    {
        get => AppleCheckedStatus == PearCheckedStatus && PearCheckedStatus == OrangeCheckedStatus
            ? AppleCheckedStatus
            : null;
        set
        {
            if (value is not { } selected || value == CheckedAllStatus)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _appleCheckedStatus, selected, nameof(AppleCheckedStatus));
            this.RaiseAndSetIfChanged(ref _pearCheckedStatus, selected, nameof(PearCheckedStatus));
            this.RaiseAndSetIfChanged(ref _orangeCheckedStatus, selected, nameof(OrangeCheckedStatus));
            this.RaisePropertyChanged(nameof(CheckedAllStatus));
        }
    }

    private bool _appleCheckedStatus;
    private bool _pearCheckedStatus = true;
    private bool _orangeCheckedStatus = true;

    /// <summary>
    /// Whether the apple is selected in the select-all example.
    /// </summary>
    public bool AppleCheckedStatus
    {
        get => _appleCheckedStatus;
        set => SetFruitChecked(ref _appleCheckedStatus, value, nameof(AppleCheckedStatus));
    }

    /// <summary>
    /// Whether the pear is selected in the select-all example.
    /// </summary>
    public bool PearCheckedStatus
    {
        get => _pearCheckedStatus;
        set => SetFruitChecked(ref _pearCheckedStatus, value, nameof(PearCheckedStatus));
    }

    /// <summary>
    /// Whether the orange is selected in the select-all example.
    /// </summary>
    public bool OrangeCheckedStatus
    {
        get => _orangeCheckedStatus;
        set => SetFruitChecked(ref _orangeCheckedStatus, value, nameof(OrangeCheckedStatus));
    }

    private IList<CheckBoxOption>? _checkBoxOptions;

    /// <summary>
    /// Localized options for the group with a disabled orange.
    /// </summary>
    public IList<CheckBoxOption>? CheckBoxOptions
    {
        get => _checkBoxOptions;
        set => this.RaiseAndSetIfChanged(ref _checkBoxOptions, value);
    }

    private IList? _defaultCheckBoxOptions;

    /// <summary>
    /// Selection of the basic data-bound group, initially the pear.
    /// </summary>
    public IList? DefaultCheckBoxOptions
    {
        get => _defaultCheckBoxOptions;
        set => this.RaiseAndSetIfChanged(ref _defaultCheckBoxOptions, value);
    }

    private IList<CheckBoxOption>? _twoWayCheckBoxOptions;

    /// <summary>
    /// Localized options for the two-way binding example.
    /// </summary>
    public IList<CheckBoxOption>? TwoWayCheckBoxOptions
    {
        get => _twoWayCheckBoxOptions;
        set => this.RaiseAndSetIfChanged(ref _twoWayCheckBoxOptions, value);
    }

    private IList? _twoWayCheckedOptions;

    /// <summary>
    /// Current selection observed by the summary and edited by the example buttons.
    /// </summary>
    public IList? TwoWayCheckedOptions
    {
        get => _twoWayCheckedOptions;
        set
        {
            if (ReferenceEquals(_twoWayCheckedOptions, value))
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _twoWayCheckedOptions, value);
            ConfigureTwoWayCheckedOptionsCollectionChangedSource(value);
        }
    }

    private string? _twoWayCheckedSummary;

    /// <summary>
    /// Localized summary of the current selection.
    /// </summary>
    public string? TwoWayCheckedSummary
    {
        get => _twoWayCheckedSummary;
        set => this.RaiseAndSetIfChanged(ref _twoWayCheckedSummary, value);
    }

    private INotifyCollectionChanged? _twoWayCheckedOptionsCollectionChangedSource;

    /// <summary>
    /// Toggles the controlled option from a separate button.
    /// </summary>
    public ReactiveCommand<Unit, Unit> CheckStatusCommand { get; }
    /// <summary>
    /// Enables or disables the controlled option.
    /// </summary>
    public ReactiveCommand<Unit, Unit> EnableStatusCommand { get; }
    /// <summary>
    /// Adds the pear to the bound collection if absent.
    /// </summary>
    public ReactiveCommand<Unit, Unit> AddPearToTwoWayCheckedItemsCommand { get; }
    /// <summary>
    /// Removes every item from the bound selection.
    /// </summary>
    public ReactiveCommand<Unit, Unit> ClearTwoWayCheckedItemsCommand { get; }

    /// <summary>
    /// Creates the examples for the supplied gallery screen.
    /// </summary>
    public CheckBoxViewModel(IScreen screen)
    {
        HostScreen = screen;

        EnableStatusCommand = ReactiveCommand.Create(HandleStatus);
        CheckStatusCommand  = ReactiveCommand.Create(HandleCheckStatus);
        AddPearToTwoWayCheckedItemsCommand = ReactiveCommand.Create(HandleAddPearToTwoWayCheckedItems);
        ClearTwoWayCheckedItemsCommand     = ReactiveCommand.Create(HandleClearTwoWayCheckedItems);
    }

    private void SetFruitChecked(ref bool field, bool value, string propertyName)
    {
        if (field != value)
        {
            this.RaiseAndSetIfChanged(ref field, value, propertyName);
            this.RaisePropertyChanged(nameof(CheckedAllStatus));
        }
    }

    private void HandleCheckStatus()
    {
        ControlledCheckBoxCheckedStatus = !ControlledCheckBoxCheckedStatus;
    }

    private void HandleStatus()
    {
        ControlledCheckBoxEnabledStatus = !ControlledCheckBoxEnabledStatus;
    }

    internal void RefreshLocalizedTexts()
    {
        SetupCheckBtnText();
        SetupEnabledBtnText();
        SetupControlledCheckBoxText();

        var apple  = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentApple, "Apple");
        var pear   = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentPear, "Pear");
        var orange = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentOrange, "Orange");
        CheckBoxOption[] basic =
        [
            new() { Content = apple },
            new() { Content = pear },
            new() { Content = orange, IsEnabled = false }
        ];
        CheckBoxOption[] twoWay =
        [
            new() { Content = apple },
            new() { Content = pear },
            new() { Content = orange }
        ];

        // Replacing a source can publish a new selection. Map both fruit lists before that write-back.
        var basicSelection = LocalizeSelection(CheckBoxOptions, DefaultCheckBoxOptions, basic, 1);
        var twoWaySelection = LocalizeSelection(TwoWayCheckBoxOptions, TwoWayCheckedOptions, twoWay, 0);
        CheckBoxOptions        = basic;
        DefaultCheckBoxOptions = basicSelection;
        TwoWayCheckBoxOptions  = twoWay;
        TwoWayCheckedOptions   = twoWaySelection;
    }

    private static ObservableCollection<CheckBoxOption> LocalizeSelection(
        IList<CheckBoxOption>? previous, IList? selection, CheckBoxOption[] localized, int initialIndex)
    {
        if (previous is null)
        {
            return [localized[initialIndex]];
        }

        var result = new ObservableCollection<CheckBoxOption>();
        for (var index = 0; index < previous.Count; ++index)
        {
            if (selection?.Contains(previous[index]) == true)
            {
                result.Add(localized[index]);
            }
        }
        return result;
    }

    private void SetupCheckBtnText()
    {
        CheckStatusBtnText = ControlledCheckBoxCheckedStatus == true
            ? CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentUncheck, "UnCheck")
            : CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentCheck, "Check");
    }

    private void SetupEnabledBtnText()
    {
        if (ControlledCheckBoxEnabledStatus)
        {
            EnableStatusBtnText = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentDisable, "Disable");
        }
        else
        {
            EnableStatusBtnText = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentEnable, "Enable");
        }
    }

    private void SetupControlledCheckBoxText()
    {
        var checkedText = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentUnchecked, "UnChecked");
        if (ControlledCheckBoxCheckedStatus.HasValue && ControlledCheckBoxCheckedStatus.Value)
        {
            checkedText = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentChecked, "Checked");
        }

        var enabledText = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentDisabled, "Disabled");
        if (ControlledCheckBoxEnabledStatus)
        {
            enabledText = CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentEnabled, "Enabled");
        }

        ControlledCheckBoxText = CheckBoxShowCaseLanguage.Format(
            CheckBoxShowCaseLangResourceKind.P2ControlledStatusFormat,
            "{0}-{1}",
            checkedText,
            enabledText);
    }

    private void HandleAddPearToTwoWayCheckedItems()
    {
        if (TwoWayCheckBoxOptions is not [_, var pear, _])
        {
            return;
        }

        if (TwoWayCheckedOptions == null)
        {
            TwoWayCheckedOptions = new ObservableCollection<CheckBoxOption>
            {
                pear
            };
            return;
        }

        if (!TwoWayCheckedOptions.Contains(pear))
        {
            TwoWayCheckedOptions.Add(pear);
        }
    }

    private void HandleClearTwoWayCheckedItems()
    {
        TwoWayCheckedOptions?.Clear();
    }

    private void ConfigureTwoWayCheckedOptionsCollectionChangedSource(IList? checkedOptions)
    {
        if (_twoWayCheckedOptionsCollectionChangedSource != null)
        {
            _twoWayCheckedOptionsCollectionChangedSource.CollectionChanged -= HandleTwoWayCheckedOptionsCollectionChanged;
            _twoWayCheckedOptionsCollectionChangedSource = null;
        }

        _twoWayCheckedOptionsCollectionChangedSource = checkedOptions as INotifyCollectionChanged;
        if (_twoWayCheckedOptionsCollectionChangedSource != null)
        {
            _twoWayCheckedOptionsCollectionChangedSource.CollectionChanged += HandleTwoWayCheckedOptionsCollectionChanged;
        }

        UpdateTwoWayCheckedSummary();
    }

    private void HandleTwoWayCheckedOptionsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (ReferenceEquals(sender, _twoWayCheckedOptionsCollectionChangedSource))
        {
            UpdateTwoWayCheckedSummary();
        }
    }

    private void UpdateTwoWayCheckedSummary()
    {
        var selectedTexts = new List<string>();
        if (TwoWayCheckedOptions != null)
        {
            foreach (var option in TwoWayCheckedOptions)
            {
                if (option is CheckBoxOption checkBoxOption && checkBoxOption.Content is not null)
                {
                    selectedTexts.Add(checkBoxOption.Content.ToString() ?? string.Empty);
                }
            }
        }

        var selectedText = selectedTexts.Count > 0
            ? string.Join(", ", selectedTexts)
            : CheckBoxShowCaseLanguage.Get(CheckBoxShowCaseLangResourceKind.P2ContentNone, "None");
        TwoWayCheckedSummary = CheckBoxShowCaseLanguage.Format(
            CheckBoxShowCaseLangResourceKind.P2TwoWayCheckedSummaryFormat,
            "Selected: {0}",
            selectedText);
    }

}
