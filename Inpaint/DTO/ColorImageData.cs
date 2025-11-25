namespace Inpaint.DTO;

public class ColorImageData
{
    private readonly byte[] _rgb;

    public int Width { get; }
    public int Height { get; }

    public ColorImageData(int width, int height, byte[] rgb)
    {
        Width = width;
        Height = height;
        _rgb = rgb;
    }

    public ColorImageData GetClearClone()
    {
        var bytes = new byte[Width * Height * 3];
        return new ColorImageData(Width, Height, bytes);
    }
    
    public byte[] GetPixels() => _rgb;

}