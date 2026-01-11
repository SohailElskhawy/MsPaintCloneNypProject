using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MsPaintCloneNypProject
{
    public class RectangleStrategy : IDrawingStrategy
    {
        Point startPoint;
        Point endPoint;
        Rectangle previewRectangle;
        Rectangle finalRectangle;
        private bool isDrawing = false;

        public void OnMouseDown(Canvas canvas, Point point, Color color)
        {
            startPoint = point;
            endPoint = point;
            finalRectangle = null;
            isDrawing = true;
            
            // Create preview rectangle once and reuse it
            previewRectangle = new Rectangle
            {
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 2,
                Width = 0,
                Height = 0
            };
            Canvas.SetLeft(previewRectangle, startPoint.X);
            Canvas.SetTop(previewRectangle, startPoint.Y);
            canvas.Children.Add(previewRectangle);
        }

        public void OnMouseMove(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing || previewRectangle == null) return;

            // Update existing rectangle properties instead of creating new ones
            endPoint = point;
            previewRectangle.Width = Math.Abs(endPoint.X - startPoint.X);
            previewRectangle.Height = Math.Abs(endPoint.Y - startPoint.Y);
            Canvas.SetLeft(previewRectangle, Math.Min(startPoint.X, endPoint.X));
            Canvas.SetTop(previewRectangle, Math.Min(startPoint.Y, endPoint.Y));
        }

        public void OnMouseUp(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing) return;
            
            isDrawing = false;
            endPoint = point;

            // Remove preview rectangle
            if (previewRectangle != null)
            {
                canvas.Children.Remove(previewRectangle);
                previewRectangle = null;
            }

            double width = Math.Abs(endPoint.X - startPoint.X);
            double height = Math.Abs(endPoint.Y - startPoint.Y);

            // Only create rectangle if it has some size (at least 1 pixel)
            if (width > 0 || height > 0)
            {
                finalRectangle = new Rectangle
                {
                    Stroke = new SolidColorBrush(color),
                    StrokeThickness = 2,
                    Width = Math.Max(width, 1), // Minimum 1 pixel
                    Height = Math.Max(height, 1) // Minimum 1 pixel
                };
                Canvas.SetLeft(finalRectangle, Math.Min(startPoint.X, endPoint.X));
                Canvas.SetTop(finalRectangle, Math.Min(startPoint.Y, endPoint.Y));
                canvas.Children.Add(finalRectangle);
            }
        }

        public List<UIElement> GetCreatedElements()
        {
            var elements = finalRectangle != null ? new List<UIElement> { finalRectangle } : new List<UIElement>();
            finalRectangle = null; // Clear reference after returning
            return elements;
        }
    }
}