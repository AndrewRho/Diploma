using System.Windows.Media.Imaging;
using Inpaint.DTO;

namespace Inpaint.Abstractions;

public interface IDataService
{
    ColorImageData LoadImage(string path);
    GrayImageData GetGrayImageData(ColorImageData data);
    BitmapSource GetBitmapSource(GrayImageData data);
    void RemovePixels(GrayImageData data, Area mask);
    
    void SetMask(ColorImageData data, Area mask);
    void SaveImage(string path, ColorImageData data);
}