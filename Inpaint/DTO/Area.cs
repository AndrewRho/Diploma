using Inpaint.JTO;

namespace Inpaint.DTO;

public class Area
{
    public double X1 { get; }
    public double Y1 { get; }
    public double Width { get; }
    public double Height { get; }

    public double X2 => X1 + Width - 1;
    public double Y2 => Y1 + Height - 1;
    
    public Area(double x1, double y1, double width, double height)
    {
        X1 = x1;
        Y1 = y1;
        Width = width;
        Height = height;
    }

    public Area(AreaJson area)
    {
        X1 = area.X1;
        Y1 = area.Y1;
        Width = area.X2 - area.X1 + 1;
        Height = area.Y2 - area.Y1 + 1;
    }

    public override string ToString()
    {
        return $"{X1:0} : {Y1:0}, {Width:0} x {Height:0}";
    }

    public AreaJson GetJson()
    {
        return new AreaJson
        {
            X1 = X1,
            Y1 = Y1,
            X2 = X2,
            Y2 = Y2
        };
    }
}