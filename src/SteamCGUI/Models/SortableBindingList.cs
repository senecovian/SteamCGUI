using System.ComponentModel;

namespace SteamCGUI.Models;

public sealed class SortableBindingList<T> : BindingList<T>
{
    private PropertyDescriptor? _property;
    private ListSortDirection _direction;

    public SortableBindingList()
    {
    }

    public SortableBindingList(IEnumerable<T> items) : base([.. items])
    {
    }

    protected override bool SupportsSortingCore => true;

    protected override bool IsSortedCore => _property is not null;

    protected override PropertyDescriptor? SortPropertyCore => _property;

    protected override ListSortDirection SortDirectionCore => _direction;

    protected override void ApplySortCore(PropertyDescriptor property, ListSortDirection direction)
    {
        _property = property;
        _direction = direction;
        var items = (List<T>)Items;
        var comparer = Comparer<object?>.Create((left, right) => left is string first && right is string second
            ? StringComparer.CurrentCultureIgnoreCase.Compare(first, second)
            : Comparer<object?>.Default.Compare(left, right));
        T[] sorted = direction == ListSortDirection.Ascending
            ? [.. items.OrderBy(item => property.GetValue(item), comparer)]
            : [.. items.OrderByDescending(item => property.GetValue(item), comparer)];
        items.Clear();
        items.AddRange(sorted);
        ResetBindings();
    }

    protected override void RemoveSortCore() => _property = null;

    public void Replace(IEnumerable<T> items)
    {
        RaiseListChangedEvents = false;
        Clear();
        foreach (var item in items)
        {
            Add(item);
        }

        RaiseListChangedEvents = true;
        if (_property is { } property)
        {
            ApplySortCore(property, _direction);
        }
        else
        {
            ResetBindings();
        }
    }
}
