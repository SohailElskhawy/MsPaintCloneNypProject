using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MsPaintCloneNypProject
{
    public class StarStrategy : IDrawingStrategy
    {
        Point startPoint;
        Point endPoint;
        Polygon previewStar;
        Polygon finalStar;
        private bool isDrawing = false;

        public void OnMouseDown(Canvas canvas, Point point, Color color)
        {
            startPoint = point;
            endPoint = point;
            finalStar = null;
            isDrawing = true;
            
            // Create preview star once and reuse it
            previewStar = new Polygon
            {
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };
            UpdateStarPoints(previewStar, startPoint, endPoint);
            canvas.Children.Add(previewStar);
        }

        public void OnMouseMove(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing || previewStar == null) return;

            // Update existing star points instead of creating new polygon
            endPoint = point;
            UpdateStarPoints(previewStar, startPoint, endPoint);
        }

        public void OnMouseUp(Canvas canvas, Point point, Color color)
        {
            if (!isDrawing) return;
            
            isDrawing = false;
            endPoint = point;

            // Remove preview star
            if (previewStar != null)
            {
                canvas.Children.Remove(previewStar);
                previewStar = null;
            }

            double width = Math.Abs(endPoint.X - startPoint.X);
            double height = Math.Abs(endPoint.Y - startPoint.Y);

            // Only create star if it has some size (at least 1 pixel)
            if (width > 0 || height > 0)
            {
                finalStar = CreateStar(startPoint, endPoint, color);
                canvas.Children.Add(finalStar);
            }
        }

        public List<UIElement> GetCreatedElements()
        {
            var elements = finalStar != null ? new List<UIElement> { finalStar } : new List<UIElement>();
            finalStar = null; // Clear reference after returning
            return elements;
        }

        private void UpdateStarPoints(Polygon star, Point start, Point end)
        {
            double centerX = (start.X + end.X) / 2;
            double centerY = (start.Y + end.Y) / 2;
            double width = Math.Abs(end.X - start.X);
            double height = Math.Abs(end.Y - start.Y);
            double outerRadius = Math.Min(width, height) / 2;
            double innerRadius = outerRadius * 0.4; // Inner points are 40% of outer radius

            PointCollection points = new PointCollection();
            int numPoints = 5; // 5-pointed star

            for (int i = 0; i < numPoints * 2; i++)
            {
                double angle = Math.PI / 2 + i * Math.PI / numPoints; // Start from top
                double radius = i % 2 == 0 ? outerRadius : innerRadius;
                
                double x = centerX + radius * Math.Cos(angle);
                double y = centerY - radius * Math.Sin(angle);
                points.Add(new Point(x, y));
            }

            star.Points = points;
        }

        private Polygon CreateStar(Point start, Point end, Color color)
        {
            Polygon star = new Polygon
            {
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 2,
                Fill = Brushes.Transparent
            };
            
            UpdateStarPoints(star, start, end);
            return star;
        }
    }
}