using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MsPaintCloneNypProject
{
    public class PencilStrategy : IDrawingStrategy
    {
        private Point lastPoint;
        private List<UIElement> currentStroke;
        private bool isDrawing = false;
        private const double MinimumDistance = 1.0;

        public void OnMouseDown(Canvas canvas, Point point, Color color)
        {
            lastPoint = point;
            currentStroke = new List<UIElement>();
            isDrawing = true;
        }

        public void OnMouseMove(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing) return;

            double distance = Math.Sqrt(Math.Pow(point.X - lastPoint.X, 2) + Math.Pow(point.Y - lastPoint.Y, 2));
            if (distance < MinimumDistance) return;

            Line line = new Line
            {
                Stroke = new SolidColorBrush(color),
                Opacity = 0.5,
                StrokeThickness = 2,
                X1 = lastPoint.X,
                Y1 = lastPoint.Y,
                X2 = point.X,
                Y2 = point.Y
            };
            canvas.Children.Add(line);
            currentStroke.Add(line);
            lastPoint = point;
        }

        public void OnMouseUp(Canvas canvas, Point point, Color color)
        {
            isDrawing = false;
        }

        public List<UIElement> GetCreatedElements()
        {
            var elements = currentStroke != null ? new List<UIElement>(currentStroke) : new List<UIElement>();
            currentStroke = null;
            return elements;
        }

    }
}