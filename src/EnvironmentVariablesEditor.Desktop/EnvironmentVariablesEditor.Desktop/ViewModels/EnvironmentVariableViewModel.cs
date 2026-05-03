using System.ComponentModel;

namespace EnvironmentVariablesEditor.Desktop.ViewModels;

public class EnvironmentVariableViewModel : INotifyPropertyChanged
{
    private string value = string.Empty;

    public required string Name { get; init; }

    public string Value
    {
        get => value;
        set
        {
            if (this.value != value)
            {
                this.value = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
