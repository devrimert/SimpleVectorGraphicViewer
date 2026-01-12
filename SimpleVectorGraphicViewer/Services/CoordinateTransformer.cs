using SimpleVectorGraphicViewer.Model;

namespace SimpleVectorGraphicViewer.Services
{
    /// <summary>
    /// Transforms coordinates from Cartesian space to WPF screen space.
    /// </summary>
    public class CoordinateTransformer
    {
        private readonly double _canvasWidth;
        private readonly double _canvasHeight;
        private readonly double _scaleFactor;
        private readonly double _offsetX;
        private readonly double _offsetY;

        /// <summary>
        /// Initialize transformer with canvas dimensions and scale.
        /// </summary>
        /// <param name="canvasWidth">Canvas width in pixels</param>
        /// <param name="canvasHeight">Canvas height in pixels</param>
        /// <param name="scaleFactor">Scale multiplier (1.0 = 100%, 2.0 = 200%)</param>
        /// <param name="offsetX">Horizontal offset from canvas center</param>
        /// <param name="offsetY">Vertical offset from canvas center</param>
        public CoordinateTransformer(double canvasWidth, double canvasHeight, double scaleFactor, double offsetX = 0, double offsetY = 0)
        {
            _canvasWidth = canvasWidth > 0
                ? canvasWidth
                : throw new ArgumentOutOfRangeException(nameof(canvasWidth), canvasWidth, "Canvas width must be positive");

            _canvasHeight = canvasHeight > 0
                ? canvasHeight
                : throw new ArgumentOutOfRangeException(nameof(canvasHeight), canvasHeight, "Canvas height must be positive");

            _scaleFactor = scaleFactor > 0
                ? scaleFactor
                : throw new ArgumentOutOfRangeException(nameof(scaleFactor), scaleFactor, "Scale factor must be positive");

            _offsetX = offsetX;
            _offsetY = offsetY;
        }

        /// <summary>
        /// Converts a Cartesian point to screen coordinates.
        /// Formula:
        ///   screenX = (cartesianX * scaleFactor) + centerX + offsetX
        ///   screenY = (centerY - cartesianY * scaleFactor) + offsetY
        /// </summary>
        public System.Windows.Point Transform(Point2D cartesianPoint)
        {
            var centerX = _canvasWidth / 2.0;
            var centerY = _canvasHeight / 2.0;

            var screenX = (cartesianPoint.X * _scaleFactor) + centerX + _offsetX;
            var screenY = (centerY - (cartesianPoint.Y * _scaleFactor)) + _offsetY;

            return new System.Windows.Point(screenX, screenY);
        }

        /// <summary>
        /// Converts radius/distance from Cartesian to screen space by multiplying with scale factor.
        /// </summary>
        public double TransformDistance(double cartesianDistance)
        {
            return cartesianDistance * _scaleFactor;
        }

        /// <summary>
        /// Gets the bounding rect in screen coordinates from Cartesian bounds.
        /// </summary>
        public System.Windows.Rect TransformBounds(ShapeBounds cartesianBounds)
        {
            var topLeft = Transform(new Point2D(cartesianBounds.MinX, cartesianBounds.MaxY));
            var bottomRight = Transform(new Point2D(cartesianBounds.MaxX, cartesianBounds.MinY));

            var left = Math.Min(topLeft.X, bottomRight.X);
            var top = Math.Min(topLeft.Y, bottomRight.Y);
            var width = Math.Abs(bottomRight.X - topLeft.X);
            var height = Math.Abs(bottomRight.Y - topLeft.Y);

            return new System.Windows.Rect(left, top, width, height);
        }
    }
}