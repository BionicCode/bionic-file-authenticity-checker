namespace BionicFileAuthenticityChecker.Main;

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public string StatusMessage
    {
        get => (string)GetValue(StatusMessageProperty); 
        set => SetValue(StatusMessageProperty, value);
    }

    public static readonly DependencyProperty StatusMessageProperty =
        DependencyProperty.Register(
            nameof(StatusMessage), 
            typeof(string), 
            typeof(MainWindow), 
            new PropertyMetadata(string.Empty));

    public StatusId StatusId
    {
        get => (StatusId)GetValue(StatusIdProperty);
        set => SetValue(StatusIdProperty, value);
    }

    public static readonly DependencyProperty StatusIdProperty =
        DependencyProperty.Register(
            nameof(StatusId),
            typeof(StatusId),
            typeof(MainWindow),
            new PropertyMetadata(StatusId.Undefined));

    public string FilePath
    {
        get => (string)GetValue(FilePathProperty);
        set => SetValue(FilePathProperty, value);
    }

    public static readonly DependencyProperty FilePathProperty =
        DependencyProperty.Register(
            nameof(FilePath),
            typeof(string),
            typeof(MainWindow),
            new PropertyMetadata(string.Empty));

    public MainWindow()
    {
        InitializeComponent();

        DataContext = this;
        FilePath = string.Empty;
        StatusMessage = StatusMessages.AwaitInput;
        StatusId = StatusId.AwaitInput;
    }

    private void OpenFilePickerDialogOnButtonClicked(object sender, RoutedEventArgs e)
    {

    }

    private void AuthenticateFileOnButtonClicked(object sender, RoutedEventArgs e)
    {

    }
}
