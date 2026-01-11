using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace MsPaintCloneNypProject
{
    public class DrawCommand : ICommand
    {
        private Canvas canvas;
        private List<UIElement> elements;

        public DrawCommand(Canvas canvas, List<UIElement> elements)
        {
            this.canvas = canvas;
            this.elements = elements;
        }

        public void Execute()
        {
            foreach (var element in elements)
            {
                canvas.Children.Add(element);
            }
        }

        public void Undo()
        {
            foreach (var element in elements)
            {
                canvas.Children.Remove(element);
            }
        }
    }
}