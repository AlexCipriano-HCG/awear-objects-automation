using System.Windows;
using Awear.Generation.Configuration;
using Awear.Generation.Discovery;

namespace Awear.Gui;

public partial class MainWindow : Window
{
    private AwearGenerationOptions? _options;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            _options = AwearConfigLoader.Load();
            UnityProjectPathText.Text = _options.UnityProjectPath;
        }
        catch (Exception ex)
        {
            ShowError($"Configuration error: {ex.Message}");
        }
    }

    private void DiscoverButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = string.Empty;

        if (_options is null)
        {
            ShowError("Configuration failed to load — fix appsettings.Local.json and restart.");
            return;
        }

        try
        {
            var typeNames = AwearObjectTypeDiscovery.GetAllDerivedAwearObjCfgClassNames(_options.UnityProjectPath);
            TypeNamesListBox.ItemsSource = typeNames.Order().ToList();
            ResultCountText.Text = $"{typeNames.Count} type(s) found";
        }
        catch (Exception ex)
        {
            ShowError($"Discovery failed: {ex.Message}");
        }
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
    }
}
