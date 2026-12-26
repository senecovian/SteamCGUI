using System.Collections.ObjectModel;
using System.ComponentModel;

namespace SteamCGUI.Models;

public abstract class ObservableModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public void NotifyChanged() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
}

public static class ObservableCollectionExtensions
{
    public static void Replace<T>(this ObservableCollection<T> collection, IEnumerable<T> items)
    {
        T[] values = [.. items];
        collection.Clear();
        foreach (var value in values)
        {
            collection.Add(value);
        }
    }
}
