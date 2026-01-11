using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MsPaintCloneNypProject
{
    public class TextStrategy : IDrawingStrategy
    {
        private TextBox activeTextBox;
        private List<UIElement> elements;
        private RoutedEventHandler lostFocusHandler;

        public void OnMouseDown(Canvas canvas, Point point, Color color)
        {
            // Finalize any existing text box before creating a new one
            if (activeTextBox != null)
            {
                FinalizeText(canvas);
            }

            activeTextBox = new TextBox
            {
                Foreground = new SolidColorBrush(color),
                Background = Brushes.Transparent,
                BorderBrush = Brushes.Transparent,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                MinWidth = 100,
                MinHeight = 30,
                FontSize = 16
            };

            Canvas.SetLeft(activeTextBox, point.X);
            Canvas.SetTop(activeTextBox, point.Y);

            canvas.Children.Add(activeTextBox);
            activeTextBox.Focus();

            // Store handler reference for cleanup
            var textBox = activeTextBox;
            lostFocusHandler = (s, e) =>
            {
                if (textBox != null && canvas.Children.Contains(textBox) && string.IsNullOrWhiteSpace(textBox.Text))
                {
                    canvas.Children.Remove(textBox);
                    // Clear elements list if it contained this empty textbox
                    if (elements != null && elements.Contains(textBox))
                    {
                        elements.Clear();
                    }
                }
                
                // Unsubscribe to prevent memory leak
                if (textBox != null)
                {
                    textBox.LostFocus -= lostFocusHandler;
                }
            };

            activeTextBox.LostFocus += lostFocusHandler;
            elements = new List<UIElement> { activeTextBox };
        }

        public void OnMouseMove(Canvas canvas, Point point, Color color)
        {
            // Text tool doesn't need mouse move behavior
        }

        public void OnMouseUp(Canvas canvas, Point point, Color color)
        {
            // Text tool doesn't need mouse up behavior
        }

        private void FinalizeText(Canvas canvas)
        {
            if (activeTextBox != null)
            {
                // Unsubscribe event handler to prevent memory leak
                if (lostFocusHandler != null)
                {
                    activeTextBox.LostFocus -= lostFocusHandler;
                    lostFocusHandler = null;
                }

                if (string.IsNullOrWhiteSpace(activeTextBox.Text))
                {
                    if (canvas.Children.Contains(activeTextBox))
                    {
                        canvas.Children.Remove(activeTextBox);
                    }
                    elements?.Clear();
                }
                
                activeTextBox = null;
            }
        }

        public List<UIElement> GetCreatedElements()
        {
            // Return a copy and clear the reference to prevent issues
            var result = elements != null ? new List<UIElement>(elements) : new List<UIElement>();
            elements = null; // Clear reference after returning
            return result;
        }
    }
}