using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using Inpaint.DTO;

namespace Inpaint.VTO;

public class AreaFrame
{
    public Rectangle Rectangle { get; }
    public Ellipse[] Corners { get; }
    
    public Area RepresentingArea { get; private set; }

    public AreaFrame(Rectangle rectangle, Ellipse[] corners, Area representingArea)
    {
        Rectangle = rectangle;
        Corners = corners;
        RepresentingArea = representingArea;
    }

    public bool IsContains(Ellipse corner)
    {
        return Corners.Any(x => x == corner);
    }

    public void ProcessMoved(Ellipse corner, double xn,  double yn)
    {
        // TL, TR, BL, BR

        var a = RepresentingArea;
        var width = 0.0;
        var height = 0.0;

        if (corner == Corners[0])
        {
            width = Math.Max( a.X2 - xn + 1, 10);
            height = Math.Max( a.Y2 - yn + 1, 10);
            RepresentingArea = new Area(xn, yn, width, height);
        }

        if (corner == Corners[1])
        {
            width = Math.Max( xn - a.X1 + 1, 10);
            height = Math.Max( a.Y2 - yn + 1, 10);
            RepresentingArea = new Area(a.X1, yn, width, height);
        }

        if (corner == Corners[2])
        {
            width = Math.Max(a.X2 - xn + 1, 10);
            height = Math.Max(yn - a.Y1 + 1, 10);
            RepresentingArea = new Area(xn, a.Y1, width, height);
        }
        
        if (corner == Corners[3])
        {
            width = Math.Max( xn - a.X1 + 1, 10);
            height = Math.Max(yn - a.Y1 + 1, 10);
            RepresentingArea = new Area(a.X1, a.Y1, width, height);
        }

        a = RepresentingArea;

        SetCorner(0, a.X1, a.Y1);
        SetCorner(1, a.X2, a.Y1);
        SetCorner(2, a.X1, a.Y2);
        SetCorner(3, a.X2, a.Y2);

        Rectangle.Width = width;
        Rectangle.Height = height;
        
        Canvas.SetLeft(Rectangle, a.X1);
        Canvas.SetTop(Rectangle, a.Y1);
    }
    
    public override string ToString()
    {
        return RepresentingArea.ToString();
    }

    public FrameworkElement[] GetKids()
    {
        var els = Corners.Cast<FrameworkElement>().ToList();
        els.Add(Rectangle);
        return els.ToArray();
    }

    private void SetCorner(int ix, double x, double y)
    {
        Canvas.SetLeft(Corners[ix], x - 5);
        Canvas.SetTop(Corners[ix], y - 5);
    }
}