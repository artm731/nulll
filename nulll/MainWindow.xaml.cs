using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GeometricFigures
{
    public partial class MainWindow : Window
    {
        private Triangle triangle;
        private Rectangle rectangle;
        private readonly Random rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void CreateRandomTriangle()
        {
            int w = (int)Scene.Width;
            int h = (int)Scene.Height;
            Point2D p1 = new Point2D(rnd.Next(0, w), rnd.Next(0, h));
            Point2D p2 = new Point2D(rnd.Next(0, w), rnd.Next(0, h));
            Point2D p3 = new Point2D(rnd.Next(0, w), rnd.Next(0, h));
            triangle = new Triangle(p1, p2, p3);
        }

        private void CreateRandomRectangle()
        {
            int w = (int)Scene.Width;
            int h = (int)Scene.Height;
            int rectW = rnd.Next(20, w / 2);
            int rectH = rnd.Next(20, h / 2);
            Point2D topLeft = new Point2D(rnd.Next(0, w - rectW), rnd.Next(0, h - rectH));
            rectangle = new Rectangle(topLeft, rectW, rectH);
        }

        public void DrawLine(Point2D p1, Point2D p2)
        {
            Line line = new Line();
            line.Stroke = Brushes.Red;
            line.StrokeThickness = 3;
            line.X1 = p1.X;
            line.Y1 = p1.Y;
            line.X2 = p2.X;
            line.Y2 = p2.Y;
            Scene.Children.Add(line);
        }

        public void DrawTriangle(Triangle tr)
        {
            DrawLine(tr.P1, tr.P2);
            DrawLine(tr.P2, tr.P3);
            DrawLine(tr.P3, tr.P1);
        }

        public void DrawRectangle(Rectangle rect)
        {
            Point2D topLeft = rect.TopLeft;
            Point2D topRight = new Point2D(topLeft.X + rect.Width, topLeft.Y);
            Point2D bottomRight = new Point2D(topLeft.X + rect.Width, topLeft.Y + rect.Height);
            Point2D bottomLeft = new Point2D(topLeft.X, topLeft.Y + rect.Height);

            DrawLine(topLeft, topRight);
            DrawLine(topRight, bottomRight);
            DrawLine(bottomRight, bottomLeft);
            DrawLine(bottomLeft, topLeft);
        }

        private void RedrawAll()
        {
            Scene.Children.Clear();
            if (triangle != null) DrawTriangle(triangle);
            if (rectangle != null) DrawRectangle(rectangle);
        }

        private void BtnCreateTriangle_Click(object sender, RoutedEventArgs e)
        {
            CreateRandomTriangle();
            RedrawAll();
        }

        private void BtnCreateRectangle_Click(object sender, RoutedEventArgs e)
        {
            CreateRandomRectangle();
            RedrawAll();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            triangle = null;
            rectangle = null;
            Scene.Children.Clear();
        }

        private void MoveAllFigures(int dx, int dy)
        {
            if (triangle != null)
            {
                triangle.AddX(dx);
                triangle.AddY(dy);
            }
            if (rectangle != null)
            {
                rectangle.AddX(dx);
                rectangle.AddY(dy);
            }
            RedrawAll();
        }

        private void BtnMoveLeft_Click(object sender, RoutedEventArgs e)
        {
            MoveAllFigures(-10, 0);
        }

        private void BtnMoveRight_Click(object sender, RoutedEventArgs e)
        {
            MoveAllFigures(10, 0);
        }

        private void BtnMoveUp_Click(object sender, RoutedEventArgs e)
        {
            MoveAllFigures(0, -10);
        }

        private void BtnMoveDown_Click(object sender, RoutedEventArgs e)
        {
            MoveAllFigures(0, 10);
        }
    }
}