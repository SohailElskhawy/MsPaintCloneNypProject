using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using System.IO;

namespace MsPaintCloneNypProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>


    public partial class MainWindow : Window
    {
        private readonly Stack<ICommand> undoStack = new Stack<ICommand>();
        private readonly Stack<ICommand> redoStack = new Stack<ICommand>();

        Color currentColor = Colors.Black;
        string currentToolName = "Pen";
        private IDrawingStrategy drawingStrategy;
        private bool isDrawing = false;
        

        public MainWindow()
        {
            InitializeComponent();
            drawingStrategy = new PenStrategy();
            UpdateStatusText();
            UpdateActiveToolButton(PenButton, null);
            SetColor(BlackColorButton, null);
        }

        private void UpdateStatusText()
        {
            StatusText.Text = $"Tool: {currentToolName} | Color: {currentColor}";
        }

        private void SetColor(object sender, RoutedEventArgs e)
        {
            foreach (var child in ColorGrid.Children)
            {
                if (child is Button button)
                {
                    button.BorderThickness = new Thickness(1);
                }

                if (sender is Button clickedButton)
                {
                    clickedButton.BorderThickness = new Thickness(3);
                    if (clickedButton.Background is SolidColorBrush brush)
                    {
                        currentColor = brush.Color;
                        UpdateStatusText();
                    }

                }
            }
        }

        private Point ClampToCanvas(Point point)
        {
            double x = Math.Max(0, Math.Min(point.X, DrawingCanvas.ActualWidth));
            double y = Math.Max(0, Math.Min(point.Y, DrawingCanvas.ActualHeight));
            return new Point(x, y);
        }



        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            isDrawing = true;
            
            // Don't capture mouse for text tool to allow proper focus management
            if (currentToolName != "Text")
            {
                DrawingCanvas.CaptureMouse();
            }

            Point position = ClampToCanvas(e.GetPosition(DrawingCanvas));
            drawingStrategy.OnMouseDown(DrawingCanvas, position, currentColor);
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                Point position = ClampToCanvas(e.GetPosition(DrawingCanvas));
                drawingStrategy.OnMouseMove(DrawingCanvas, position, currentColor);
            }
        }


        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (isDrawing)
            {
                isDrawing = false;
                
                // Only release mouse capture if it was captured
                if (DrawingCanvas.IsMouseCaptured)
                {
                    DrawingCanvas.ReleaseMouseCapture();
                }
                
                Point position = ClampToCanvas(e.GetPosition(DrawingCanvas));
                drawingStrategy.OnMouseUp(DrawingCanvas, position, currentColor);

                
                List<UIElement> createdElements = drawingStrategy.GetCreatedElements();
                if (createdElements != null && createdElements.Count > 0)
                {
                    DrawCommand command = new DrawCommand(DrawingCanvas, createdElements);
                    undoStack.Push(command);
                    redoStack.Clear();
                }
            }
        }

        private void SelectTool(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                currentToolName = button.Tag?.ToString() ?? "Pen";
                switch (currentToolName)
                {
                    case "Pen":
                        drawingStrategy = new PenStrategy();
                        break;
                    case "Pencil":
                        drawingStrategy = new PencilStrategy();
                        break;
                    case "Rectangle":
                        drawingStrategy = new RectangleStrategy();
                        break;
                    case "Ellipse":
                        drawingStrategy = new EllipseStrategy();
                        break;
                    case "Line":
                        drawingStrategy = new LineStrategy();
                        break;
                    case "Text":
                        drawingStrategy = new TextStrategy();
                        break;
                    case "Star":
                        drawingStrategy = new StarStrategy();
                        break;
                }
            }
            UpdateStatusText();
            UpdateActiveToolButton(sender, e);
        }

        private void UpdateActiveToolButton(object sender, RoutedEventArgs e)
        {
            foreach (var child in ToolPanel.Children)
            {
                if (child is Button button)
                {
                    button.Background = Brushes.White;
                }
            }
            if (sender is Button activeButton)
            {
                activeButton.Background = Brushes.LightGray;
            }
        }


        private void ClearCanvas(object sender, RoutedEventArgs e)
        {
            if (DrawingCanvas.Children.Count > 0)
            {
                ClearCommand command = new ClearCommand(DrawingCanvas);
                command.Execute();
                undoStack.Push(command);
                redoStack.Clear();
            }
        }

        private void Undo(object sender, RoutedEventArgs e)
        {
            if (undoStack.Count > 0)
            {
                ICommand command = undoStack.Pop();
                command.Undo();
                redoStack.Push(command);
            }
        }

        private void Redo(object sender, RoutedEventArgs e)
        {
            if (redoStack.Count > 0)
            {
                ICommand command = redoStack.Pop();
                command.Execute();
                undoStack.Push(command);
            }
        }

        private void SaveCanvas(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Bitmap Image (.bmp)|*.bmp|PNG Image (.png)|*.png",
                DefaultExt = ".bmp"
            };

            if (saveFileDialog.ShowDialog() != true) return;

            // Create render target with white background
            RenderTargetBitmap renderBitmap = RenderCanvasWithBackground();

            // Determine encoder based on file extension
            BitmapEncoder encoder = saveFileDialog.FileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                ? new PngBitmapEncoder()
                : new BmpBitmapEncoder();

            encoder.Frames.Add(BitmapFrame.Create(renderBitmap));

            try
            {
                using var fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create);
                encoder.Save(fileStream);
                MessageBox.Show("Canvas saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private RenderTargetBitmap RenderCanvasWithBackground()
        {
            DrawingVisual visual = new DrawingVisual();
            using (DrawingContext context = visual.RenderOpen())
            {
                context.DrawRectangle(Brushes.White, null,
                    new Rect(0, 0, DrawingCanvas.ActualWidth, DrawingCanvas.ActualHeight));
                context.DrawRectangle(new VisualBrush(DrawingCanvas), null,
                    new Rect(0, 0, DrawingCanvas.ActualWidth, DrawingCanvas.ActualHeight));
            }

            RenderTargetBitmap renderBitmap = new RenderTargetBitmap(
                (int)DrawingCanvas.ActualWidth,
                (int)DrawingCanvas.ActualHeight,
                96d, 96d,
                PixelFormats.Pbgra32);

            renderBitmap.Render(visual);
            return renderBitmap;
        }
    }
}