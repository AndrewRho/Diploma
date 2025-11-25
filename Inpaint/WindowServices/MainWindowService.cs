using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Inpaint.Abstractions;
using Inpaint.DTO;
using Inpaint.VTO;
using Microsoft.Win32;

namespace Inpaint.WindowServices;

public class MainWindowService : IMainWindowService
{
    private const string CornerTopLeft = "cornerTopLeft";
    private const string CornerTopRight = "cornerTopRight";
    private const string CornerBottomLeft = "cornerBottomLeft";
    private const string CornerBottomRight = "cornerBottomRight";
    
    private readonly IConfigService _configService;
    private readonly IDataService _dataService;
    private readonly IPythonService _pythonService;
    
    private readonly List<AreaFrame> _maskAreas = new();
    private Canvas? _canvasOriginal;

    private Ellipse? _movingCorner;
    private string? _originalFile;
    private string? _outFile;
    
    public Action<Action>? DispatchedAction { get; set; }

    public Canvas CanvasOriginal
    {
        set
        {
            _canvasOriginal = value;
            _canvasOriginal.MouseDown += CanvasMouseDown;
            _canvasOriginal.MouseMove += CanvasMouseMove;
            _canvasOriginal.MouseUp += CanvasMouseUp;
        }
    }
    public ListBox? ListBoxAreas { get; set; }
    public Image? ImageMask { get; set; }

    public MainWindowService(
        IConfigService configService, 
        IDataService dataService,
        IPythonService pythonService)
    {
        _configService = configService;
        _dataService = dataService;
        _pythonService = pythonService;
    }

    public void LoadLastWork()
    {
        var config = _configService.LoadConfig();
        if (!string.IsNullOrEmpty(config.LastFileName))
        {
            _originalFile = config.LastFileName;
            LoadOriginalFile();
        }

        foreach (var a in config.LastAreas)
        {
            var area = new Area(a);
            AddAreaToElements(area);
        }
    }

    public void LoadImage()
    {
        if (_canvasOriginal == null)
        {
            return;
        }
        
        var config = _configService.LoadConfig();
        
        var od = new OpenFileDialog
        {
            InitialDirectory = config.InitialImageFolder,
            Filter = config.ImageFilter
        };
        
        var dialogResult = od.ShowDialog();
        if (dialogResult.HasValue && dialogResult.Value)
        {
            _originalFile = od.FileName;
            LoadOriginalFile();
        }
        
        ListBoxAreas?.Items.Clear();
        if (_canvasOriginal != null)
        {
            foreach (var a in _maskAreas)
            {
                var kids = a.GetKids();
                foreach (var k in kids)
                {
                    _canvasOriginal.Children.Remove(k);
                }
            }
        }
        
        _maskAreas.Clear();
    }

    private void LoadOriginalFile()
    {
        if (_originalFile == null || _canvasOriginal == null || !File.Exists(_originalFile))
        {
            return;
        }
        
        var bitmap = new BitmapImage(new Uri(_originalFile));
        var image = GetElement<Image>(_canvasOriginal);
            
        if (image == null)
        {
            image = new Image { Source = bitmap};
            _canvasOriginal.Children.Add(image);
        }
        else
        {
            image.Source = bitmap;
        }
            
        image.Width = bitmap.PixelWidth;
        image.Height = bitmap.PixelHeight;
            
        _canvasOriginal.Width = bitmap.PixelWidth;
        _canvasOriginal.Height = bitmap.PixelHeight;
    }

    public void CreateMaskZone()
    {
        if (_canvasOriginal == null)
        {
            return;
        }
        
        var image = GetElement<Image>(_canvasOriginal);
        if (image == null)
        {
            return;
        }
        
        var width = image.Width/2;
        var height = image.Height/2;

        var x1 = width / 2;
        var y1 = height / 2;
        
        var area = new Area(x1, y1,  width, height);
        AddAreaToElements(area);
    }

    private void AddAreaToElements(Area area)
    {
        var tagSuffix = $"_area_{_maskAreas.Count - 1}";
        var e1 = AddCornerEllipse(area.X1, area.Y1, CornerTopLeft + tagSuffix, Cursors.SizeNWSE);
        var e2 = AddCornerEllipse(area.X2, area.Y1, CornerTopRight + tagSuffix, Cursors.SizeNESW);
        var e3 = AddCornerEllipse(area.X1, area.Y2, CornerBottomLeft + tagSuffix, Cursors.SizeNESW);
        var e4 = AddCornerEllipse(area.X2, area.Y2, CornerBottomRight + tagSuffix, Cursors.SizeNWSE);
        var rect = AddFrame( area.X1, area.Y1, area.Width, area.Height, "frame" + tagSuffix);
        
        var areaFrame = new AreaFrame(rect, [e1, e2, e3, e4], area);
        _maskAreas.Add(areaFrame);
        ListBoxAreas?.Items.Add(areaFrame);
    }

    public void ProcessWindowClosing(CancelEventArgs e)
    {
        var button = MessageBox.Show(
            "Ви впевнені, що хочете вийти?",
            "Зараз вийдемо!",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        
        if (button == MessageBoxResult.No)
        {
            e.Cancel = true;
            return;
        }
        
        var config = _configService.LoadConfig();
        config.LastFileName = _originalFile ?? string.Empty;
        config.LastAreas = _maskAreas.Select(x => x.RepresentingArea.GetJson()).ToArray();
        _configService.SaveConfig();
    }

    public Task ProcessImage(IProcessLogger logger)
    {
        if (_originalFile == null || !_maskAreas.Any() || ImageMask == null)
        {
            return Task.CompletedTask;
        }

        var data = _dataService.LoadImage(_originalFile);
        var clone = data.GetClearClone();
        
        foreach (var area in _maskAreas)
        {
            _dataService.SetMask(clone, area.RepresentingArea);
        }
        
        var config = _configService.LoadConfig();
        var maskFileName = $"{config.MaskImageFolder}\\{Guid.NewGuid()}.png";
        _dataService.SaveImage(maskFileName, clone);

        if (DispatchedAction != null)
        {
            DispatchedAction(() =>
            {
                var source = new BitmapImage(new Uri(maskFileName));
                ImageMask.Source = source;
                ImageMask.Width = source.PixelWidth;
                ImageMask.Height = source.PixelHeight;
            });
        }

        _outFile = $"{config.ProcessImageFolder}\\{Guid.NewGuid()}.png";
        
        _pythonService.ExecuteInpaintScript(
            logger,
            _originalFile,
            maskFileName,
            _outFile,
            data.Width,
            data.Height,
            config.Prompt,
            config.NegativePrompt);
        
        return Task.CompletedTask;
    }

    public Task AnalyzeImage(IProcessLogger logger)
    {
        if ( _outFile == null)
        {
            return Task.CompletedTask;
        }
        
        _pythonService.ExecuteAnalysisScript(logger, _outFile);
        return Task.CompletedTask;
    }

    public Task AnalyzeCustomImage(IProcessLogger logger, string fileName)
    {
        _pythonService.ExecuteAnalysisScript(logger, fileName);
        return Task.CompletedTask;
    }

    public BitmapSource? GetProcessingResult()
    {
        if (string.IsNullOrWhiteSpace(_outFile) || !File.Exists(_outFile))
        {
            return null;
        }

        return new BitmapImage(new Uri(_outFile));
    }

    private Rectangle AddFrame(double x, double y, double width, double height, string tag)
    {
        if (_canvasOriginal == null)
        {
            throw new Exception("Canvas not initialized");
        }

        var rectangle = new Rectangle
        {
            Width = width,
            Height = height,
            Stroke = new SolidColorBrush(Colors.LawnGreen),
            Tag = tag
        };
        
        Canvas.SetLeft(rectangle, x);
        Canvas.SetTop(rectangle, y);
        
        _canvasOriginal.Children.Add(rectangle);
        
        rectangle.MouseDown += CanvasMouseDown;
        rectangle.MouseMove += CanvasMouseMove;
        rectangle.MouseUp += CanvasMouseUp;
        return rectangle;
    }
    
    private Ellipse AddCornerEllipse(double x, double y, string tag, Cursor cursor)
    {
        if (_canvasOriginal == null)
        {
            throw new Exception("Canvas not initialized");
        }
        
        var el = new Ellipse
        {
            Width = 11,
            Height = 11,
            Fill = new SolidColorBrush(Colors.LawnGreen),
            Tag = tag,
            Cursor = cursor
        };
        Canvas.SetLeft(el, x - 5);
        Canvas.SetTop(el, y - 5);
        
        _canvasOriginal.Children.Add(el);

        el.MouseDown += CanvasMouseDown;
        el.MouseMove += CanvasMouseMove;
        el.MouseUp += CanvasMouseUp;

        return el;
    }

    private void CanvasMouseDown(object sender, MouseButtonEventArgs e)
    {
        var corners = GetElements<Ellipse>(_canvasOriginal);
        var mPos = e.GetPosition(_canvasOriginal);
        foreach (var c in corners)
        {
            var cPos = new Point(Canvas.GetLeft(c) + 5, Canvas.GetTop(c) + 5);
            var delta = cPos - mPos;
            if (delta.Length < 10)
            {
                _movingCorner = c;
                return;
            }
        }
    }

    private void CanvasMouseUp(object sender, MouseButtonEventArgs e)
    {
        _movingCorner = null;
    }

    private void CanvasMouseMove(object sender, MouseEventArgs e)
    {
        if (_movingCorner == null)
        {
            return;
        }

        var xn = e.GetPosition(_canvasOriginal).X;
        var yn = e.GetPosition(_canvasOriginal).Y;
        
        Canvas.SetLeft(_movingCorner,  xn - 5);
        Canvas.SetTop(_movingCorner, yn - 5);

        var frame = _maskAreas.Single(x => x.IsContains(_movingCorner));
        frame.ProcessMoved(_movingCorner, xn, yn);
        ListBoxAreas?.Items.Refresh();
    }

    private static T? GetElement<T>(Canvas? canvas, object? tag = null) where T : FrameworkElement, new()
    {
        if (canvas == null)
        {
            return null;
        }
        
        foreach (var e in canvas.Children)
        {
            if (e is T cast && cast.Tag == tag)
            {
                return cast;
            }
        }

        return null;
    }

    private static T[] GetElements<T>(Canvas? canvas) where T : FrameworkElement, new()
    {
        if (canvas == null)
        {
            return [];
        }
        
        var list = new List<T>();
        
        foreach (var e in canvas.Children)
        {
            if (e is T cast)
            {
                list.Add(cast);
            }
        }

        return list.ToArray();
    }
}