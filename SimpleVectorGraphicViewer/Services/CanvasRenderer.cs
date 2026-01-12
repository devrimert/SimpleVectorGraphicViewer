using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using SimpleVectorGraphicViewer.Model;

namespace SimpleVectorGraphicViewer.Services
{
    /// <summary>
    /// Drawing engine for Canvas object.
    /// </summary>
    public class CanvasRenderer
    {
        private readonly Canvas _canvas;
        private readonly CoordinateTransformer _transformer;
        private const double DEFAULT_STROKE_THICKNESS = 1.0;
        /// <summary>
        /// Render engine specified for a canvas. Converts carthesian coordinates to canvas world.
        /// </summary>
        /// <param name="canvas">Canvas that holds the shapes.</param>
        /// <param name="transformer">Transformer that transforms the carthesian coordinates for desired canvas.</param>
        public CanvasRenderer(Canvas canvas, CoordinateTransformer transformer)
        {
            _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
            _transformer = transformer ?? throw new ArgumentNullException(nameof(transformer));
        }
        /// <summary>
        /// Clears the existing shapes (if there is any) then rerenders the shapes.
        /// </summary>
        /// <param name="shapes">Enumerable collection of shape objects.</param>
        public void RenderShapes(IEnumerable<IShape> shapes)
        {
            _canvas.Children.Clear();

            foreach (var shape in shapes)
            {
                DrawShape(shape);
            }
        }
        
        private void DrawShape(IShape shape)
        {
            switch (shape)
            {
                case LineShape line:
                    DrawLine(line);
                    break;
                case CircleShape circle:
                    DrawCircle(circle);
                    break;
                case TriangleShape triangle:
                    DrawTriangle(triangle);
                    break;
            }
        }

        private void DrawLine(LineShape line)
        {
            var p1 = _transformer.Transform(line.Start);
            var p2 = _transformer.Transform(line.End);

            var uiLine = new Line
            {
                X1 = p1.X,
                Y1 = p1.Y,
                X2 = p2.X,
                Y2 = p2.Y,
                Stroke = ColorToBrush(line.Color),
                StrokeThickness = _transformer.TransformDistance(DEFAULT_STROKE_THICKNESS)
            };

            _canvas.Children.Add(uiLine);
        }

        private void DrawCircle(CircleShape circle)
        {
            var center = _transformer.Transform(circle.Center);
            var radius = _transformer.TransformDistance(circle.Radius);

            var uiCircle = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = ColorToBrush(circle.Color),
                StrokeThickness = _transformer.TransformDistance(DEFAULT_STROKE_THICKNESS)
            };

            if (circle.Filled)
                uiCircle.Fill = ColorToBrush(circle.Color);

            Canvas.SetLeft(uiCircle, center.X - radius);
            Canvas.SetTop(uiCircle, center.Y - radius);
            _canvas.Children.Add(uiCircle);
        }

        private void DrawTriangle(TriangleShape triangle)
        {
            var p1 = _transformer.Transform(triangle.A);
            var p2 = _transformer.Transform(triangle.B);
            var p3 = _transformer.Transform(triangle.C);

            var points = new PointCollection { p1, p2, p3 };
            var uiTriangle = new Polygon
            {
                Points = points,
                Stroke = ColorToBrush(triangle.Color),
                StrokeThickness = _transformer.TransformDistance(DEFAULT_STROKE_THICKNESS)
            };

            if (triangle.Filled)
                uiTriangle.Fill = ColorToBrush(triangle.Color);

            _canvas.Children.Add(uiTriangle);
        }
        /// <summary>
        /// Converts the ColorArgb object to SolidColorBrush. Alpha included by default.
        /// </summary>
        /// <param name="includeAlpha">Whether include alpha value. True includes.</param>
        private SolidColorBrush ColorToBrush(ColorArgb color, bool includeAlpha = true)
        {
            return includeAlpha
                ? new SolidColorBrush(Color.FromArgb(color.A, color.R, color.G, color.B))
                : new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B));
        }
    }
}