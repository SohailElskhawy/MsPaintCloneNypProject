using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MsPaintCloneNypProject
{
    public interface IDrawingStrategy
    {
        void OnMouseDown(Canvas canvas, Point point, Color color);
        void OnMouseMove(Canvas canvas, Point point, Color color);
        void OnMouseUp(Canvas canvas, Point point, Color color);

        List<UIElement> GetCreatedElements();
    }
}