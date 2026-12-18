using System.Collections.Specialized;
using AtomUI.Controls.Commons;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A group of selectable desktop tags with optional multiple selection.
/// </summary>
public partial class CheckableTagGroup : AbstractCheckableTagGroup
{
    internal override ICheckableTagItemsHost CreateItemsHost(ItemsControl host)
    {
        return base.CreateItemsHost(host) ?? new PlainItemsHost(this, host);
    }

    // A plain ItemsControl cannot override its container factory. Supplying the actual tags makes
    // them direct logical children, just like the containers produced by the optimized host.
    private sealed class PlainItemsHost(CheckableTagGroup owner, ItemsControl host) : ICheckableTagItemsHost
    {
        private readonly AvaloniaList<CheckableTag> _tags = new();
        private AvaloniaList<CheckableTagOptionItem>? _options;

        public void SetOptions(AvaloniaList<CheckableTagOptionItem>? options)
        {
            if (_options is not null)
            {
                _options.CollectionChanged -= HandleCollectionChanged;
                owner.PropertyChanged -= HandleGroupPropertyChanged;
                host.ItemsSource = null;
                foreach (var tag in _tags)
                {
                    ReleaseTag(tag);
                }
                _tags.Clear();
            }

            _options = options;
            if (options is null)
            {
                return;
            }

            host.Classes.Set("semantic-scope-items", true);
            foreach (var option in options)
            {
                _tags.Add(CreateTag(option));
            }
            host.ItemsSource = _tags;
            options.CollectionChanged += HandleCollectionChanged;
            owner.PropertyChanged += HandleGroupPropertyChanged;
        }

        public void ApplyCheckedStates()
        {
            if (_options is { } options)
            {
                for (var i = 0; i < _tags.Count; i++)
                {
                    if (_tags[i].IsChecked != options[i].IsChecked)
                    {
                        _tags[i].SetCurrentValue(CheckableTag.IsCheckedProperty, options[i].IsChecked);
                    }
                }
            }
        }

        private CheckableTag CreateTag(CheckableTagOptionItem option)
        {
            var tag = new CheckableTag { DataContext = option.Source, IsChecked = option.IsChecked };
            tag.Classes.Add(CheckableTagGroupSemanticParts.ItemClass);
            ConfigureContent(tag, option);
            tag.IsCheckedChanged += HandleTagCheckedChanged;
            return tag;
        }

        private void ConfigureContent(CheckableTag tag, CheckableTagOptionItem option)
        {
            tag.ContentTemplate = owner.ItemTemplate;
            tag.Content = owner.ItemTemplate is null ? option.Content : option.Source;
        }

        private void ReleaseTag(CheckableTag tag)
        {
            tag.IsCheckedChanged -= HandleTagCheckedChanged;
            tag.ClearValue(CheckableTag.ContentTemplateProperty);
            tag.ClearValue(CheckableTag.ContentProperty);
            tag.ClearValue(DataContextProperty);
        }

        private void HandleTagCheckedChanged(object? sender, RoutedEventArgs args)
        {
            if (sender is CheckableTag tag && ReferenceEquals(tag, args.Source) && _options is { } options)
            {
                var index = _tags.IndexOf(tag);
                if (index >= 0)
                {
                    args.Handled = true;
                    owner.ChangeItemChecked(options[index], tag.IsChecked == true);
                }
            }
        }

        private void HandleGroupPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == ItemTemplateProperty && _options is { } options)
            {
                for (var i = 0; i < _tags.Count; i++)
                {
                    ConfigureContent(_tags[i], options[i]);
                }
            }
        }

        private void HandleCollectionChanged(object? sender, NotifyCollectionChangedEventArgs change)
        {
            if (_options is not { } options || !ReferenceEquals(sender, options))
            {
                return;
            }

            // The group normalizes source edits to individual changes and replaces the collection on reset.
            var oldIndex = change.OldStartingIndex;
            var newIndex = change.NewStartingIndex;
            switch (change.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    _tags.Insert(newIndex, CreateTag(options[newIndex]));
                    break;
                case NotifyCollectionChangedAction.Remove:
                    ReleaseTag(_tags[oldIndex]);
                    _tags.RemoveAt(oldIndex);
                    break;
                case NotifyCollectionChangedAction.Replace:
                    ReleaseTag(_tags[oldIndex]);
                    _tags[oldIndex] = CreateTag(options[newIndex]);
                    break;
                case NotifyCollectionChangedAction.Move:
                    _tags.Move(oldIndex, newIndex);
                    break;
                default:
                    SetOptions(options);
                    break;
            }
        }
    }
}
