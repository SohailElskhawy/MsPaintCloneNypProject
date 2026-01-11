using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MsPaintCloneNypProject
{
    public class EllipseStrategy : IDrawingStrategy
    {
        Point startPoint;
        Point endPoint;
        Ellipse previewEllipse;
        Ellipse finalEllipse;
        private bool isDrawing = false;

        public void OnMouseDown(Canvas canvas, Point point, Color color)
        {
            startPoint = point;
            endPoint = point;
            finalEllipse = null;
            isDrawing = true;
            
            // Create preview ellipse once and reuse it
            previewEllipse = new Ellipse
            {
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 2,
                Width = 0,
                Height = 0
            };
            Canvas.SetLeft(previewEllipse, startPoint.X);
            Canvas.SetTop(previewEllipse, startPoint.Y);
            canvas.Children.Add(previewEllipse);
        }

        public void OnMouseMove(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing || previewEllipse == null) return;

            // Update existing ellipse properties instead of creating new ones
            endPoint = point;
            previewEllipse.Width = Math.Abs(endPoint.X - startPoint.X);
            previewEllipse.Height = Math.Abs(endPoint.Y - startPoint.Y);
            Canvas.SetLeft(previewEllipse, Math.Min(startPoint.X, endPoint.X));
            Canvas.SetTop(previewEllipse, Math.Min(startPoint.Y, endPoint.Y));
        }

        public void OnMouseUp(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing) return;
            
            isDrawing = false;
            endPoint = point;

            // Remove preview ellipse
            if (previewEllipse != null)
            {
                canvas.Children.Remove(previewEllipse);
                previewEllipse = null;
            }

            // Calculate dimensions
            double width = Math.Abs(endPoint.X - startPoint.X);
            double height = Math.Abs(endPoint.Y - startPoint.Y);

            // Only create ellipse if it has some size
            if (width > 0 || height > 0)
            {
                finalEllipse = new Ellipse
                {
                    Stroke = new SolidColorBrush(color),
                    StrokeThickness = 2,
                    Width = Math.Max(width, 1),
                    Height = Math.Max(height, 1)
                };
                Canvas.SetLeft(finalEllipse, Math.Min(startPoint.X, endPoint.X));
                Canvas.SetTop(finalEllipse, Math.Min(startPoint.Y, endPoint.Y));
                canvas.Children.Add(finalEllipse);
            }
        }

        public List<UIElement> GetCreatedElements()
        {
            var elements = finalEllipse != null ? new List<UIElement> { finalEllipse } : new List<UIElement>();
            finalEllipse = null; // Clear reference after returning
            return elements;
        }
    }
}