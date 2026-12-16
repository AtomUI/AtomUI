using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal class DataGridHeaderViewItem : ContentControl
{
    #region 公共属性定义

    public static readonly DirectProperty<DataGridHeaderViewItem, int> LevelProperty =
        AvaloniaProperty.RegisterDirect<DataGridHeaderViewItem, int>(
            nameof(Level), o => o.Level);

    public static readonly DirectProperty<DataGridHeaderViewItem, bool> IsLeafProperty =
        AvaloniaProperty.RegisterDirect<DataGridHeaderViewItem, bool>(
            nameof(IsLeaf), o => o.IsLeaf);

    public static readonly DirectProperty<DataGridHeaderViewItem, bool> IsFrozenProperty =
        AvaloniaProperty.RegisterDirect<DataGridHeaderViewItem, bool>(nameof(IsFrozen), 
            o => o.IsFrozen,
            (o, v) => o.IsFrozen = v);

    private int _level;

    public int Level
    {
        get => _level;
        private set => SetAndRaise(LevelProperty, ref _level, value);
    }

    private bool _isLeaf;

    public bool IsLeaf
    {
        get => _isLeaf;
        internal set => SetAndRaise(IsLeafProperty, ref _isLeaf, value);
    }

    private bool _isFrozen;

    public bool IsFrozen
    {
        get => _isFrozen;
        internal set => SetAndRaise(IsFrozenProperty, ref _isFrozen, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<DataGridHeaderViewItem, Thickness> EffectiveBorderThicknessProperty =
        AvaloniaProperty.RegisterDirect<DataGridHeaderViewItem, Thickness>(
            nameof(EffectiveBorderThickness), o => o.EffectiveBorderThickness);

    private Thickness _effectiveBorderThickness;

    internal Thickness EffectiveBorderThickness
    {
        get => _effectiveBorderThickness;
        set => SetAndRaise(EffectiveBorderThicknessProperty, ref _effectiveBorderThickness, value);
    }

    internal DataGridColumn? OwningColumn { get; set; }
    internal DataGrid OwningGrid { get; set; }

    #endregion

    private RectangleGeometry? _clipGeometry;
    private IDisposable? _owningGridBinding;

    public DataGridHeaderViewItem(DataGrid owningGrid)
    {
        OwningGrid         = owningGrid;
        // The group presenter creates this item outside the grid template and calls Release on removal.
        _owningGridBinding = Bind(BorderThicknessProperty, OwningGrid[!BorderThicknessProperty]);
    }

    #region 内部协作 API

    // The view item is discarded when the group headers are rebuilt: release its binding to the grid and hand
    // the column headers it hosts back, because otherwise the grid keeps the old view item, and the columns
    // already removed from it, alive through the binding.
    internal void Release()
    {
        _owningGridBinding?.Dispose();
        _owningGridBinding = null;
        Content            = null;
        OwningColumn       = null;
    }

    internal void UpdateClipGeometry(Rect clipRect)
    {
        if (_clipGeometry is null)
        {
            _clipGeometry = new RectangleGeometry
            {
                Rect = clipRect
            };
        }
        else if (!_clipGeometry.Rect.Equals(clipRect))
        {
            _clipGeometry.Rect = clipRect;
            InvalidateVisual();
        }

        if (!ReferenceEquals(Clip, _clipGeometry))
        {
            Clip = _clipGeometry;
        }
    }

    internal void ClearClipGeometry()
    {
        if (Clip is not null)
        {
            Clip = null;
        }
    }

    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsLeafProperty)
        {
            UpdatePseudoClasses();
            CalculateEffectiveBorderThickness();
        }
        else if (change.Property == BorderThicknessProperty)
        {
            CalculateEffectiveBorderThickness();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(DataGridPseudoClass.GroupItemLeaf, IsLeaf);
    }

    private void CalculateEffectiveBorderThickness()
    {
        if (IsLeaf)
        {
            EffectiveBorderThickness = new Thickness(0, 0, BorderThickness.Right, 0);
        }
        else
        {
            EffectiveBorderThickness = new Thickness(0, 0, BorderThickness.Right, BorderThickness.Bottom);
        }
    }
}
