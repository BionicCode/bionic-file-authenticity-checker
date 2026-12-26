namespace BionicFileAuthenticityChecker.Main;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public static RoutedCommand OpenFilePickerDialogCommand = new RoutedCommand();
    public static RoutedCommand StartAuthenticationCommand = new RoutedCommand();

    private readonly MainViewModel _mainViewModel;

    public MainWindow()
    {
        InitializeComponent();

        var openFilePickerCommandBinding = new CommandBinding(
            OpenFilePickerDialogCommand, OpenFilePickerDialogExecuted, CanOpenFilePickerDialog);
        _ = CommandBindings.Add(openFilePickerCommandBinding);

        var startAuthenticationCommandBinding = new CommandBinding(
            StartAuthenticationCommand, StartAuthenticationExecuted, CanStartAuthentication);
        _ = CommandBindings.Add(startAuthenticationCommandBinding);

        _mainViewModel = new MainViewModel();
        _mainViewModel.PropertyChanged += OnViewModelPropertyChanged;
        DataContext = _mainViewModel;
    }

    private async void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(MainViewModel.FilePath):
            case nameof(MainViewModel.HashAlgorithm):
                await _mainViewModel.ComputeFileHashAsync();
                break;
            default:
                break;
        }
    }

    private void CanStartAuthentication(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = _mainViewModel.CanAuthenticate;

    private void StartAuthenticationExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        throw new NotImplementedException();
    }

    private void CanOpenFilePickerDialog(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

    private void OpenFilePickerDialogExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        string? lastSelectedFileDirectory = System.IO.Path.GetDirectoryName(_mainViewModel.FilePath);
        var  filePickerDialog = new OpenFileDialog()
        {
            CheckFileExists = true,
            CheckPathExists = true,
            Multiselect = false,
            Title = "Select a file to check",
            Filter = "All Files (*.*)|*.*",
            DereferenceLinks = true,
            InitialDirectory = !string.IsNullOrWhiteSpace(_mainViewModel.FilePath) && Directory.Exists(lastSelectedFileDirectory) 
            ? lastSelectedFileDirectory 
            : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        bool? dialogResult = filePickerDialog.ShowDialog();
        if (dialogResult == true)
        {
            _mainViewModel.FilePath = filePickerDialog.FileName;
        }
    }
}

