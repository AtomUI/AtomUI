using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace AtomUI.Controls.Commons;

internal interface ICheckableTagItemsHost
{
    void SetOptions(AvaloniaList<CheckableTagOptionItem>? options);
    void ApplyCheckedStates();
}

/// <summary>
/// Generates the tags of a group. The group owns the selection and each tag receives the current state of its option.
/// </summary>
internal abstract class AbstractCheckableTagItemsControl : ItemsControl, ICheckableTagItemsHost
{
    #region 公共属性定义

    public static readonly StyledProperty<double> ItemSpacingProperty =
        AbstractCheckableTagGroup.ItemSpacingProperty.AddOwner<AbstractCheckableTagItemsControl>();

    public static readonly StyledProperty<double> LineSpacingProperty =
        AbstractCheckableTagGroup.LineSpacingProperty.AddOwner<AbstractCheckableTagItemsControl>();

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AbstractCheckableTagGroup.OrientationProperty.AddOwner<AbstractCheckableTagItemsControl>();

    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    public double LineSpacing
    {
        get => GetValue(LineSpacingProperty);
        set => SetValue(LineSpacingProperty, value);
    }

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    #endregion

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<AbstractCheckableTag>(item, out recycleKey);
    }

    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is AbstractCheckableTag tag && item is CheckableTagOptionItem option)
        {
            tag.SetCurrentValue(ContentControl.ContentProperty, ItemTemplate is null ? option.Content : option.Source);
            tag.SetCurrentValue(AbstractCheckableTag.IsCheckedProperty, option.IsChecked);
            tag.IsCheckedChanged += HandleCheckedChanged;
        }
    }

    protected override void ClearContainerForItemOverride(Control container)
    {
        if (container is AbstractCheckableTag tag)
        {
            tag.IsCheckedChanged -= HandleCheckedChanged;
            tag.ClearValue(AbstractCheckableTag.IsCheckedProperty);
        }
        base.ClearContainerForItemOverride(container);
    }

    #region 内部协作 API

    void ICheckableTagItemsHost.SetOptions(AvaloniaList<CheckableTagOptionItem>? options)
    {
        ItemsSource = options;
    }

    void ICheckableTagItemsHost.ApplyCheckedStates()
    {
        for (var index = 0; index < ItemCount; ++index)
        {
            if (Items[index] is CheckableTagOptionItem option &&
                ContainerFromIndex(index) is AbstractCheckableTag tag && tag.IsChecked != option.IsChecked)
            {
                tag.SetCurrentValue(AbstractCheckableTag.IsCheckedProperty, option.IsChecked);
            }
        }
    }

    #endregion

    private void HandleCheckedChanged(object? sender, RoutedEventArgs args)
    {
        if (sender is AbstractCheckableTag tag && ReferenceEquals(tag, args.Source) &&
            ItemFromContainer(tag) is CheckableTagOptionItem option &&
            TemplatedParent is AbstractCheckableTagGroup group)
        {
            args.Handled = true;
            group.ChangeItemChecked(option, tag.IsChecked == true);
        }
    }
}
