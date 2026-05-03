using EnvironmentVariablesEditor.Desktop.Services;
using Microsoft.Extensions.Configuration;
using System.Windows;

namespace EnvironmentVariablesEditor.Desktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var logger = LoggingInitializer.Initialize();
            var environmentVariableService = new EnvironmentVariableService();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var viewModel = new MainViewModel(logger, environmentVariableService, configuration);

            DataContext = viewModel;
        }
    }
}