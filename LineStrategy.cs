using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MsPaintCloneNypProject
{
    public class LineStrategy : IDrawingStrategy
    {
        Point startPoint;
        Point endPoint;
        Line previewLine;
        Line finalLine;
        private bool isDrawing = false;

        public void OnMouseDown(Canvas canvas, Point point, Color color)
        {
            startPoint = point;
            endPoint = point;
            finalLine = null;
            previewLine = null;
            isDrawing = true;

            // Create preview line once and reuse it
            previewLine = new Line
            {
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 2,
                X1 = startPoint.X,
                Y1 = startPoint.Y,
                X2 = startPoint.X,
                Y2 = startPoint.Y
            };
            canvas.Children.Add(previewLine);
        }

        public void OnMouseMove(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing || previewLine == null) return;

            // Update existing line instead of creating new ones
            endPoint = point;
            previewLine.X2 = endPoint.X;
            previewLine.Y2 = endPoint.Y;

        }

        public void OnMouseUp(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing) return;

            isDrawing = false;
            endPoint = point;

            // Remove preview line
            if (previewLine != null)
            {
                canvas.Children.Remove(previewLine);
                previewLine = null;
            }

            // Create final line
            finalLine = new Line
            {
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 2,
                X1 = startPoint.X,
                Y1 = startPoint.Y,
                X2 = endPoint.X,
                Y2 = endPoint.Y
            };

            canvas.Children.Add(finalLine);
        }

        public List<UIElement> GetCreatedElements()
        {
            var elements = finalLine != null ? new List<UIElement> { finalLine } : new List<UIElement>();
            finalLine = null; // Clear reference after returning
            return elements;
        }

    }
}