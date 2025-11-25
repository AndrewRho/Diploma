using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;
using Inpaint.Abstractions;
using Microsoft.Win32;

namespace Inpaint;

public partial class MainWindow
{
    private readonly DispatcherTimer _timer;
    private readonly IMainWindowService _service;
    private Task? _processingTask;
    private ProcessLogWindow? _processingLogWindow;
    private readonly IWindowFactory _windowFactory;
    private readonly IConfigService _configService;

    public MainWindow(
        IMainWindowService service,
        IConfigService configService,
        IWindowFactory windowFactory)
    {
        _configService = configService;
        _service = service;
        _windowFactory = windowFactory;
        InitializeComponent();

        _timer = new DispatcherTimer(DispatcherPriority.Normal, Dispatcher.CurrentDispatcher)
        {
            Interval = TimeSpan.FromSeconds(1),
            IsEnabled = false
        };

        _timer.Tick += CheckProcessingTask;

        _service.CanvasOriginal = CanvasOriginal;
        _service.ListBoxAreas = ListBoxAreas;
        _service.ImageMask = ImageMask;
        _service.DispatchedAction = Dispatcher.Invoke;
        
        _service.LoadLastWork();
    }

    private void CheckProcessingTask(object? state, EventArgs e)
    {
        if (_processingTask == null || _processingLogWindow == null)
        {
            return;
        }

        if (_processingTask.IsCompleted)
        {
            _processingTask = null;
            _timer.IsEnabled = false;
            var source = _service.GetProcessingResult();
            if (source != null)
            {
                ImageResult.Source = source;
                ImageResult.Width = source.PixelWidth;
                ImageResult.Height = source.PixelHeight;
            
                MessageBox.Show("Обробку завершено", "Все добре", MessageBoxButton.OK, MessageBoxImage.Information);
                _processingLogWindow.Close();
                _processingLogWindow = null;
            }
            else
            {
                var lastLog = _processingLogWindow.GetLastLine();
                if (lastLog.StartsWith("Brisque", StringComparison.InvariantCultureIgnoreCase))
                {
                    var split = lastLog.Split(':');
                    var brisque = split[1];
                    MessageBox.Show($"Обробку завершено, результат: {brisque}", "Все добре", MessageBoxButton.OK, MessageBoxImage.Information);
                    _processingLogWindow.Close();
                    _processingLogWindow = null;
                }
                else
                {
                    _processingLogWindow = null;
                    MessageBox.Show("Критична помилка нейромережі", "Щось пішло не так",  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    private void LoadImageClicked(object sender, RoutedEventArgs e)
    {
        if (_processingTask != null)
        {
            return;
        }
        
        _service.LoadImage();        
    }

    private void CreateMaskZoneClicked(object sender, RoutedEventArgs e)
    {
        if (_processingTask != null)
        {
            return;
        }
        
        _service.CreateMaskZone();
    }

    private void ProcessImageClicked(object sender, RoutedEventArgs e)
    {
        if (_processingTask != null)
        {
            return;
        }

        var prompt = _windowFactory.CreateWindow<PromptWindow>();
        
        var result = prompt.ShowDialog();
        if (result != true)
        {
            return;
        }

        _processingLogWindow =  _windowFactory.CreateWindow<ProcessLogWindow>();
        _processingLogWindow.Show();
        _processingTask = Task.Run( () => _service.ProcessImage(_processingLogWindow));
        _timer.IsEnabled = true;
    }

    private void ExitClicked(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ConfigureClicked(object sender, RoutedEventArgs e)
    {
        var configWindow = _windowFactory.CreateWindow<ConfigWindow>();
        configWindow.ShowDialog();
    }

    private void MainWindowClosing(object? sender, CancelEventArgs e)
    {
        _service.ProcessWindowClosing(e);
    }

    private void AnalysisClicked(object sender, RoutedEventArgs e)
    {
        if (_processingTask != null)
        {
            return;
        }
        
        _processingLogWindow =  _windowFactory.CreateWindow<ProcessLogWindow>();
        _processingLogWindow.Show();
        _processingTask = Task.Run( () => _service.AnalyzeImage(_processingLogWindow));
        _timer.IsEnabled = true;
    }

    private void AnalysisCustomClicked(object sender, RoutedEventArgs e)
    {
        if (_processingTask != null)
        {
            return;
        }
        
        var config = _configService.LoadConfig();
        var od = new OpenFileDialog
        {
            Filter = config.ImageFilter,
            InitialDirectory = config.InitialImageFolder
        };
        
        var result = od.ShowDialog();
        if (result != true)
        {
            return;
        }
        
        _processingLogWindow =  _windowFactory.CreateWindow<ProcessLogWindow>();
        _processingLogWindow.Show();
        _processingTask = Task.Run( () => _service.AnalyzeCustomImage(_processingLogWindow, od.FileName));
        _timer.IsEnabled = true;
    }
}