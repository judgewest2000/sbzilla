using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.Text;

namespace Sbzilla.Views;

/// <summary>View-model for one entity tab in the vertical tab list; mirrors a <see cref="TabViewItem"/> in the (strip-hidden) TabView.</summary>
public sealed class TabListEntry : ObservableObject
{
    private string _title = "";
    private string _detail = "";
    private string _badge = "";
    private string _toolTip = "";
    private Color _color;
    private bool _isSelected;
    private string _name = "";
    private string _editName = "";
    private bool _isEditingName;
    private bool _isHovered;

    public TabListEntry(TabViewItem tab, EntityTab entity)
    {
        Tab = tab;
        Entity = entity;
    }

    public TabViewItem Tab { get; }
    public EntityTab Entity { get; }

    public string Title { get => _title; set => SetProperty(ref _title, value); }
    public string Detail { get => _detail; set => SetProperty(ref _detail, value); }
    public string ToolTip { get => _toolTip; set => SetProperty(ref _toolTip, value); }

    /// <summary>DLQ / TDLQ for dead-letter tabs, else empty.</summary>
    public string Badge
    {
        get => _badge;
        set
        {
            if (SetProperty(ref _badge, value)) OnPropertyChanged(nameof(BadgeVisibility));
        }
    }

    public Visibility BadgeVisibility => _badge.Length > 0 ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>The user's own label for this tab (see <see cref="EntityTab.TabName"/>); shown as the top line when set.</summary>
    public string Name
    {
        get => _name;
        set
        {
            if (!SetProperty(ref _name, value)) return;
            OnPropertyChanged(nameof(NameVisibility));
            OnPropertyChanged(nameof(RenameButtonVisibility));
            OnPropertyChanged(nameof(RenameToolTip));
        }
    }

    /// <summary>True while the inline name box is showing.</summary>
    public bool IsEditingName
    {
        get => _isEditingName;
        set
        {
            if (!SetProperty(ref _isEditingName, value)) return;
            OnPropertyChanged(nameof(NameVisibility));
        }
    }

    /// <summary>The text in the inline name box; only applied to <see cref="EntityTab.TabName"/> on Enter or losing focus.</summary>
    public string EditName { get => _editName; set => SetProperty(ref _editName, value); }

    public bool IsHovered
    {
        get => _isHovered;
        set
        {
            if (!SetProperty(ref _isHovered, value)) return;
            OnPropertyChanged(nameof(RenameButtonVisibility));
        }
    }

    public Visibility NameVisibility => _name.Length > 0 && !_isEditingName ? Visibility.Visible : Visibility.Collapsed;
    public Visibility RenameButtonVisibility => _isHovered || _name.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
    public string RenameToolTip => _name.Length > 0 ? "Change name" : "Set name";

    /// <summary>The namespace group's colour.</summary>
    public Color Color
    {
        get => _color;
        set
        {
            if (!SetProperty(ref _color, value)) return;
            OnPropertyChanged(nameof(Swatch));
            OnPropertyChanged(nameof(BadgeBackground));
            OnPropertyChanged(nameof(Background));
        }
    }

    /// <summary>The row's own group tint would hide the ListView's selection highlight, so the selected row is tinted more strongly.</summary>
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (!SetProperty(ref _isSelected, value)) return;
            OnPropertyChanged(nameof(Background));
            OnPropertyChanged(nameof(TitleWeight));
        }
    }

    public Brush Swatch => new SolidColorBrush(_color);
    public Brush BadgeBackground => new SolidColorBrush(GroupColors.WithAlpha(_color, 0x90));
    public Brush Background => new SolidColorBrush(GroupColors.WithAlpha(_color, _isSelected ? (byte)0x70 : (byte)0x24));
    public FontWeight TitleWeight => _isSelected ? FontWeights.SemiBold : FontWeights.Normal;

    /// <summary>What screen readers announce for the list row.</summary>
    public override string ToString() => (_name.Length > 0 ? _name + " " : "") + (_badge.Length > 0 ? $"{_title} {_badge}" : _title);
}
