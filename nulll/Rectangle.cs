public class Rectangle
{
    public Point2D TopLeft { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }

    public Rectangle(Point2D topLeft, int width, int height)
    {
        TopLeft = topLeft;
        Width = width;
        Height = height;
    }

    public void AddX(int x)
    {
        TopLeft.AddX(x);
    }

    public void AddY(int y)
    {
        TopLeft.AddY(y);
    }
}