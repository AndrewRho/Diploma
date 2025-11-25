using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Inpaint.Abstractions;
using Inpaint.DTO;

namespace Inpaint.Services;

public class DataService : IDataService
{
    public ColorImageData LoadImage(string path)
    {
        var image = new BitmapImage(new Uri(path));

        var bytesPerPixes = image.Format.BitsPerPixel / 8;

        var w = image.PixelWidth;
        var h = image.PixelHeight;

        if (image.Format != PixelFormats.Bgr32 && image.Format != PixelFormats.Bgra32)
        {
            throw new Exception("Unexpected format");
        }

        var stride = w * bytesPerPixes;
        var pixels = new byte[w*h*bytesPerPixes];

        image.CopyPixels(pixels, stride, 0);

        var data = new byte[w * h * 3];
        var dataIx = 0;
        for (var i = 0; i < pixels.Length; i += bytesPerPixes)
        {
            data[dataIx++] = pixels[i+2];
            data[dataIx++] = pixels[i+1];
            data[dataIx++] = pixels[i];
        }

        return new ColorImageData(w, h, data);
    }

    public GrayImageData GetGrayImageData(ColorImageData data)
    {
        var grayPixels = new byte[data.Width*data.Height];
        var colorPixels = data.GetPixels();
        for (var i = 0; i < grayPixels.Length; i++)
        {
            var r = colorPixels[3*i+0];
            var g = colorPixels[3*i+1];
            var b = colorPixels[3*i+2];
            
            var gray = r*0.3 + g*0.59 + b*0.11;
            
            grayPixels[i] = (byte)gray;
        }
        
        return new GrayImageData(data.Width, data.Height, grayPixels);
    }

    public BitmapSource GetBitmapSource(GrayImageData data)
    {
        var pixels = data.GetPixels();
        
        var bms = BitmapSource.Create
        (
            data.Width,
            data.Height,
            96,
            96,
            PixelFormats.Gray8,
            null, pixels, data.Width);
        return bms;
    }

    public void RemovePixels(GrayImageData data, Area mask)
    {
        var pixels = data.GetPixels();
        for (var y = (int)mask.Y1; y <= (int)mask.Y2; y++)
        {
            for (var x = (int)mask.X1; x <= (int)mask.X2; x++)
            {
                pixels[x + y*data.Width] = 0;
            }
        }
    }

    public void SetMask(ColorImageData data, Area mask)
    {
        var pixels = data.GetPixels();
        for (var y = (int)mask.Y1; y <= (int)mask.Y2; y++)
        {
            if (y < 0 || y >= data.Height)
            {
                continue;
            }
            
            for (var x = (int)mask.X1; x <= (int)mask.X2; x++)
            {
                if (x < 0 || x >= data.Width)
                {
                    continue;
                }
                
                var ix =  3*(x + y * data.Width);
                pixels[ix + 0] = 255;
                pixels[ix + 1] = 255;
                pixels[ix + 2] = 255;
            }
        }
    }

    public void SaveImage(string path, ColorImageData data)
    {
        var stride = data.Width * 4;
        var pngPixels = new byte[data.Width*data.Height*4];
        var rgbPixels = data.GetPixels();
        for (var y = 0; y < data.Height; y++)
        {
            for (var x = 0; x < data.Width; x++)
            {
                var rgbIx =  3*(x + y * data.Width);
                var r =  rgbPixels[rgbIx+0];
                var g =  rgbPixels[rgbIx+1];
                var b =  rgbPixels[rgbIx+2];
                
                var pngIx = 4*(x + y * data.Width);
                pngPixels[pngIx+0] = b;
                pngPixels[pngIx+1] = g;
                pngPixels[pngIx+2] = r;
                pngPixels[pngIx+3] = 255;
            }
        }

        var wb = new WriteableBitmap(data.Width, data.Height, 96, 96, PixelFormats.Bgra32, null);
        wb.WritePixels(new Int32Rect(0, 0, data.Width, data.Height), pngPixels, stride, 0);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(wb));

        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        encoder.Save(fs);
    }
}