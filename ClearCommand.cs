using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace MsPaintCloneNypProject
{
    public class ClearCommand : ICommand
    {
        private Canvas canvas;
        private List<UIElement> previousElements;

        public ClearCommand(Canvas canvas)
        {
            this.canvas = canvas;
            previousElements = canvas.Children.Cast<UIElement>().ToList();
        }

        public void Execute()
        {
            canvas.Children.Clear();
        }

        public void Undo()
        {
            foreach (var element in previousElements)
            {
                canvas.Children.Add(element);
            }
        }
    }
}