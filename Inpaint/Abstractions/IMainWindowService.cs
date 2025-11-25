using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Inpaint.Abstractions;

public interface IMainWindowService
{
    Canvas CanvasOriginal { set; }
    ListBox ListBoxAreas { set; }
    Image ImageMask { set; }
    Action<Action> DispatchedAction { set; }
    
    void LoadLastWork();
    void LoadImage();
    void CreateMaskZone();
    void ProcessWindowClosing(CancelEventArgs e);
    Task ProcessImage(IProcessLogger logger);
    Task AnalyzeImage(IProcessLogger logger);
    Task AnalyzeCustomImage(IProcessLogger logger, string fileName);

    BitmapSource? GetProcessingResult();
}