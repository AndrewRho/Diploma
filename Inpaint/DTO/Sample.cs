namespace Inpaint.DTO;

public class Sample
{
    public const int Size = 4;
    public const int SquareSize = Size * Size;
    public const float SquareByte = 255*255;
    
    private readonly byte[] _pixels = new byte[SquareSize];
    public float Sigma { get; private set; } = -1;
    public float Mean { get; private set; } = -1;

    public byte MinPixel { get; private set; }
    public byte MaxPixel { get; private set; }
    
    public int X0 { get;  }
    public int Y0 { get;  }

    public Sample(GrayImageData data, int x0, int y0)
    {
        X0 = x0;
        Y0 = y0;
        
        var pix = 0;
        var dataPixels = data.GetPixels();

        for (var y = y0; y < y0 + Size; y++)
        {
            var dix = y * data.Width + x0;
            
            for (var x = x0; x < x0 + Size; x++ )
            {
                var p = dataPixels[dix++];
                _pixels[pix++] = p;
            }
        }
    }

    public void Normalize(Corner avoidCorner)
    {
        var totalPixels = avoidCorner == Corner.None ? SquareSize : SquareSize - 1;
        byte minPixel = 255;
        byte maxPixel = 0;
        var avoidIndex = GetAvoidIndex(avoidCorner);

        for (var i = 0; i < SquareSize; i++)
        {
            if (i == avoidIndex)
            {
                continue;
            }
           
            var p = _pixels[i];
            if (p < minPixel)
            {
                minPixel = p;
            }

            if (p > maxPixel)
            {
                maxPixel = p;
            }
        }
       
        var dp = maxPixel - minPixel;
        if (dp > 0 && dp < 255)
        {
            for (var i = 0; i < _pixels.Length; i++)
            {
                if (i == avoidIndex)
                {
                    continue;
                }
           
                var p = _pixels[i];
                var np = ( p - minPixel )*255f/dp;
                _pixels[i] = (byte) Math.Round(np, MidpointRounding.AwayFromZero);
            }
        }

        var sum = 0;
        for (var i = 0; i < _pixels.Length; i++)
        {
            if (i == avoidIndex)
            {
                continue;
            }
            sum += _pixels[i];
        }
       
        Mean = 1f*sum/totalPixels;

        var disp = 0f;
        for( var i =0; i < _pixels.Length; i++)
        {
            if (i == avoidIndex)
            {
                continue;
            }
            
            var p = _pixels[i];
            disp += (p - Mean) * (p - Mean);
        }
        
        Sigma = (float) Math.Sqrt(disp/totalPixels);

        MinPixel = minPixel;
        MaxPixel = maxPixel;
    }

    public byte GetOriginalPixel(Corner corner, byte minPixel, byte maxPixel)
    {
        var ix = GetAvoidIndex(corner);
        var p =  _pixels[ix]; // 0 .. 255
        var dp = maxPixel - minPixel;
        var resultFloat = p*dp/255f + minPixel;
        if (resultFloat < 0)
        {
            resultFloat = 0;
        }

        if (resultFloat > 255)
        {
            resultFloat = 255;
        }
        
        return (byte) resultFloat;
    }

    private static int GetAvoidIndex(Corner avoidCorner)
    {
        var avoidIndex = -1;
        if (avoidCorner == Corner.TopLeft)
        {
            avoidIndex++;
        }
        
        if (avoidCorner == Corner.BottomRight || avoidCorner == Corner.TopRight)
        {
            avoidIndex += Size;
        }

        if (avoidCorner == Corner.BottomLeft || avoidCorner == Corner.BottomRight)
        {
            avoidIndex += Size*(Size-1);
        }

        return avoidIndex;
    }
    
    public float GetSimilarity(Sample other, Corner avoidCorner)
    {
        var avoidIndex = GetAvoidIndex(avoidCorner);
        var sum = 0f;
        for (var i = 0; i < _pixels.Length; i++)
        {
            if (i == avoidIndex)
            {
                continue;
            }
            
            var dp = Math.Abs(_pixels[i] - other._pixels[i]);
            sum += dp * dp;
        }
        
        return 1 - sum/SquareByte/ (SquareSize - 1);
    }
}