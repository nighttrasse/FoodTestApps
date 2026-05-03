using EnvironmentVariablesEditor.Desktop.Services;
using EnvironmentVariablesEditor.Desktop.ViewModels;
using Microsoft.Extensions.Configuration;
using NLog;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace EnvironmentVariablesEditor.Desktop;

public class MainViewModel
{
    private readonly ILogger logger;
    private readonly IEnvironmentVariableService environmentVariableService;

    public ObservableCollection<EnvironmentVariableViewModel> Variables { get; init; } = [];

    public MainViewModel(
        ILogger logger, 
        IEnvironmentVariableService environmentVariableService,
        IConfigurationRoot configuration)
    {
        this.logger = logger;
        this.environmentVariableService = environmentVariableService;

        LoadVariables(configuration);
    }

    private void LoadVariables(IConfigurationRoot configuration)
    {
        var names = configuration.GetSection("EnvironmentVariables").Get<List<string>>() ?? [];
        var values = environmentVariableService.GetValues(names);

        foreach (var kvp in values)
        {
            var viewModel = new EnvironmentVariableViewModel
            {
                Name = kvp.Key,
                Value = kvp.Value ?? string.Empty
            };
            viewModel.PropertyChanged += VariableViewModelPropertyChanged;
            Variables.Add(viewModel);
        }
    }

    private void VariableViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EnvironmentVariableViewModel.Value)
            && sender is EnvironmentVariableViewModel variable)
        {
            var hasChanged = environmentVariableService.SetValue(variable.Name, variable.Value);

            if (hasChanged)
            {
                logger.Info($"Переменная среды '{variable.Name}' изменена на '{variable.Value}'");
            }
        }
    }
}
