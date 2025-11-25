namespace Inpaint.DTO;

public class GrayImageData
{
    private readonly byte[] _pixels;
    public int Width { get; }
    public int Height { get; }

    public GrayImageData(int width, int height, byte[] pixels)
    {
        Width = width;
        Height = height;
        _pixels = pixels;
    }
    
    public byte[] GetPixels() => _pixels;

    public void SetPixel(int x, int y, byte value)
    {
        _pixels[y * Width + x] = value;
    }

    public byte GetPixel(int x, int y)
    {
        return _pixels[y * Width + x];
    }
}