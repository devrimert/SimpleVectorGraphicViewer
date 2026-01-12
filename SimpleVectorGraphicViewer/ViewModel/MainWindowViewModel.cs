using SimpleVectorGraphicViewer.Model;
using SimpleVectorGraphicViewer.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SimpleVectorGraphicViewer.ViewModel
{
    public class MainWindowViewModel : ViewModelBase
    {
        #region Constants

        private const double DEFAULT_SCALE_PERCENTAGE = 100.0;
        private const double CANVAS_PADDING_RATIO = 0.95;
        private const string DEFAULT_STATUS_MESSAGE = "Ready to open a file.";
        private const string DEFAULT_FILE_NAME = "No file opened.";
        private const string DEFAULT_FILEPICK_FILTER = "JSON Files (*.json)|*.json|All files (*.*)|*.*";

        #endregion

        #region Fields

        private bool _isDocumentOpen;
        private string _currentFileName = DEFAULT_FILE_NAME;
        private double _scalePercentage = DEFAULT_SCALE_PERCENTAGE;
        private string _statusMessage = DEFAULT_STATUS_MESSAGE;
        private ObservableCollection<IShape> _shapes = new();
        private Size _canvasSize;
        private Canvas? _canvas;
        private Color _canvasBackground = (Color)ColorConverter.ConvertFromString("#F0F0F0");
        private CanvasRenderer? _renderer;

        #endregion

        #region Properties

        public bool IsDocumentOpen { get => _isDocumentOpen; set => SetProperty(ref _isDocumentOpen, value); }
        public string CurrentFileName { get => _currentFileName; set => SetProperty(ref _currentFileName, value); }
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        public ObservableCollection<IShape> Shapes { get => _shapes; set => SetProperty(ref _shapes, value); }
        public Color CanvasBackground { get => _canvasBackground; set => SetProperty(ref _canvasBackground, value);  }
        public double ScalePercentage
        {
            get => _scalePercentage;
            set
            {
                if (SetProperty(ref _scalePercentage, value))
                {
                    RenderShapes();
                }
            }
        }
        public Size CanvasSize
        {
            get => _canvasSize;
            set
            {
                if (SetProperty(ref _canvasSize, value))
                {
                    AutoFitIfNeeded();
                    RenderShapes();
                }
            }
        }


        #endregion

        #region Commands

        public ICommand OpenFileCommand { get; }
        public ICommand ResetViewCommand { get; }
        public ICommand SetCanvasBackgroundCommand { get; }

        #endregion

        #region Constructor

        public MainWindowViewModel()
        {
            OpenFileCommand = new RelayCommand(OpenFile);
            ResetViewCommand = new RelayCommand(ResetView, () => IsDocumentOpen);
            SetCanvasBackgroundCommand = new RelayCommand<object?>(SetCanvasBackground);
        }

        #endregion

        #region Init

        /// <summary>
        /// Call the canvas from Code-Behind
        /// </summary>
        public void InitializeCanvas(Canvas canvas)
        {
            _canvas = canvas;
        }


        #endregion

        #region Command Methods

        /// <summary>
        /// Opens desired file and starts drawing process.
        /// </summary>
        private void OpenFile()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                // TODO: Supported file types can be detected automatically with a registery class when multiple formats are supported
                Filter = DEFAULT_FILEPICK_FILTER
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    // Create correct parser by using factory.
                    var parser = ShapeParserFactory.CreateParser(dialog.FileName);
                    var shapes = parser.LoadShapes(dialog.FileName);

                    Shapes = new ObservableCollection<IShape>(shapes);
                    CurrentFileName = Path.GetFileName(dialog.FileName);
                    IsDocumentOpen = true;
                    AutoFitIfNeeded();
                    RenderShapes();
                    StatusMessage = $"Loaded {shapes.Count} shapes from {Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Error: {ex.Message}";
                    System.Windows.MessageBox.Show($"Failed to load file: {ex.Message}", "Error");
                }
            }
        }

        /// <summary>
        /// Deletes all shapes and clears the canvas.
        /// </summary>
        private void ResetView()
        {
            Shapes.Clear();
            CurrentFileName = DEFAULT_FILE_NAME;
            IsDocumentOpen = false;
            ScalePercentage = DEFAULT_SCALE_PERCENTAGE;
            StatusMessage = "View resetted.";
            _canvas?.Children.Clear();
        }

        /// <summary>
        /// Sets the canvas background.
        /// </summary>
        /// <param name="parameter">Color parameter provided by the clicked button.</param>
        private void SetCanvasBackground(object? parameter)
        {
            if (parameter is Color color)
            {
                CanvasBackground = color;
                StatusMessage = $"Canvas background changed to #{color.R:X2}{color.G:X2}{color.B:X2}";
            }
            else
            {
                StatusMessage = "Invalid color parameter";
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Scale the model if its necessary.
        /// </summary>
        private void AutoFitIfNeeded()
        {
            if (!IsDocumentOpen || Shapes.Count == 0 || CanvasSize.Width == 0)
                return;

            var bounds = CalculateBounds();
            if (bounds == null)
                return;

            
            double centerX = CanvasSize.Width / 2.0;
            double centerY = CanvasSize.Height / 2.0;

            double availableX = centerX * CANVAS_PADDING_RATIO;
            double availableY = centerY * CANVAS_PADDING_RATIO;

            // does bound fit?
            bool fitsHorizontally = (bounds.MinX >= -availableX) && (bounds.MaxX <= availableX);
            bool fitsVertically = (bounds.MinY >= -availableY) && (bounds.MaxY <= availableY);

            if (fitsHorizontally && fitsVertically)
            {
                ScalePercentage = 100.0;
                return;
            }

            // calculate the scape
            double scaleX = availableX / Math.Max(bounds.MaxX, Math.Abs(bounds.MinX));
            double scaleY = availableY / Math.Max(bounds.MaxY, Math.Abs(bounds.MinY));
            double newScale = Math.Min(scaleX, scaleY);

            ScalePercentage = newScale * 100.0;
        }

        /// <summary>
        /// Rendering trigger. It draws all the shapes to the canvas.
        /// </summary>
        private void RenderShapes()
        {
            if (_canvas == null || !IsDocumentOpen || Shapes.Count == 0 || CanvasSize.Width == 0)
                return;

            var transformer = new CoordinateTransformer(
                CanvasSize.Width,
                CanvasSize.Height,
                ScalePercentage / DEFAULT_SCALE_PERCENTAGE
            );

            _renderer = new CanvasRenderer(_canvas, transformer);
            _renderer.RenderShapes(Shapes);
        }

        /// <summary>
        /// Bounding box of all the shapes.
        /// </summary>
        private ShapeBounds? CalculateBounds()
        {
            if (Shapes == null || Shapes.Count == 0)
                return null;

            double minX = double.MaxValue;
            double maxX = double.MinValue;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            foreach (var shape in Shapes)
            {
                var shapeBounds = shape.GetBounds();
                minX = Math.Min(minX, shapeBounds.MinX);
                maxX = Math.Max(maxX, shapeBounds.MaxX);
                minY = Math.Min(minY, shapeBounds.MinY);
                maxY = Math.Max(maxY, shapeBounds.MaxY);
            }

            if (double.IsInfinity(minX) || double.IsInfinity(maxX))
                return null;

            return new ShapeBounds(minX, minY, maxX, maxY);
        }

        #endregion
    }
}
