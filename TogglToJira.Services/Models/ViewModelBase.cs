using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TogglToJira.Services.Models;

public abstract class ViewModelBase: INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null,
        params string[] dependencies)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);

        foreach (var dependency in dependencies)
            OnPropertyChanged(dependency);

        return true;
    }
}