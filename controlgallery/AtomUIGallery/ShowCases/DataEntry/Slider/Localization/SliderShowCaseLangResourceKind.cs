namespace AtomUIGallery.Localization;

/// <summary>
/// Resource keys for the Slider examples and semantic preview.
/// </summary>
[LanguageCatalog]
public enum SliderShowCaseLangResourceKind
{
    /// <summary>
    /// Caption for the example gallery.
    /// </summary>
    ScenarioExamples,
    /// <summary>
    /// Category shown above the examples.
    /// </summary>
    ComponentCategory,
    /// <summary>
    /// Status badge in the page header.
    /// </summary>
    ComponentStatusStable,
    /// <summary>
    /// Localized subtitle next to the control name.
    /// </summary>
    PageSubtitle,
    /// <summary>
    /// Summary of the input modes available on this page.
    /// </summary>
    PageDescription,
    /// <summary>
    /// Heading for scalar and interval inputs.
    /// </summary>
    BasicTitle,
    /// <summary>
    /// Instructions for selecting values and disabling input.
    /// </summary>
    BasicDescription,
    /// <summary>
    /// Heading for the gradient range with three handles.
    /// </summary>
    MultiHandleTitle,
    /// <summary>
    /// Explains how to select more than two values.
    /// </summary>
    MultiHandleDescription,
    /// <summary>
    /// Heading for the individual handle switches.
    /// </summary>
    DisabledHandleTitle,
    /// <summary>
    /// Explains how locked handles limit their neighbours.
    /// </summary>
    DisabledHandleDescription,
    /// <summary>
    /// Heading for the two-way range binding.
    /// </summary>
    RangeValuesBindingTitle,
    /// <summary>
    /// Explains dragging the interval and observing the bound values.
    /// </summary>
    RangeValuesBindingDescription,
    /// <summary>
    /// Heading for the percentage example.
    /// </summary>
    CustomizeTooltipTitle,
    /// <summary>
    /// Explains the composite format applied to the tooltip.
    /// </summary>
    CustomizeTooltipDescription,
    /// <summary>
    /// Heading for the upright rails.
    /// </summary>
    VerticalTitle,
    /// <summary>
    /// Describes how to use the vertical examples.
    /// </summary>
    VerticalDescription,
    /// <summary>
    /// Heading for labeled marks.
    /// </summary>
    GraduatedSliderTitle,
    /// <summary>
    /// Explains the difference between filling a range and snapping to marks.
    /// </summary>
    GraduatedSliderDescription,
    /// <summary>
    /// Label of the switch shared by the basic examples.
    /// </summary>
    P2TextEnabled,
    /// <summary>
    /// Caption above the sliders with a filled selection.
    /// </summary>
    P2TextIncludedTrue,
    /// <summary>
    /// Caption above the discrete sliders with the fill hidden.
    /// </summary>
    P2TextIncludedFalse,
    /// <summary>
    /// Label preceding the live values of the two-way binding.
    /// </summary>
    P2TextBoundRangeValues,
    /// <summary>
    /// Caption of the action that supplies a new interval.
    /// </summary>
    P2ContentSetRange,
    /// <summary>
    /// Caption of the action that brings both handles to zero.
    /// </summary>
    P2ContentClear,
    /// <summary>
    /// Switch for locking the left handle.
    /// </summary>
    P2ContentDisabledHandle1,
    /// <summary>
    /// Switch for locking the middle handle.
    /// </summary>
    P2ContentDisabledHandle2,
    /// <summary>
    /// Switch for locking the right handle.
    /// </summary>
    P2ContentDisabledHandle3,
    /// <summary>
    /// Description of each draggable handle in the semantic preview.
    /// </summary>
    SemanticHandleDescription,
    /// <summary>
    /// Heading for the scoped part style examples.
    /// </summary>
    SemanticPartStyleTitle,
    /// <summary>
    /// Describes how the generated styles customize individual parts.
    /// </summary>
    SemanticPartStyleDescription,
    /// <summary>
    /// Description of the full background rail.
    /// </summary>
    SemanticRailDescription,
    /// <summary>
    /// Description of the slider as the owner of all parts.
    /// </summary>
    SemanticRootDescription,
    /// <summary>
    /// Description of one filled segment between adjacent values.
    /// </summary>
    SemanticTrackDescription,
    /// <summary>
    /// Description of the background spanning the entire selected interval.
    /// </summary>
    SemanticTracksDescription
}
