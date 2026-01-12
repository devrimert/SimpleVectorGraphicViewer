namespace SimpleVectorGraphicViewer.Model
{
    /// <summary>
    /// Interface for all drawable shapes.
    /// </summary>
    public interface IShape
    {
        /// <summary>
        /// Type of the shape.
        /// </summary>
        ShapeType Type { get; }

        /// <summary>
        /// Color of the shape in ARGB format
        /// </summary>
        ColorArgb Color { get; }

        /// <summary>
        /// Whether the shape should be filled
        /// </summary>
        bool Filled { get; }

        /// <summary>
        /// Gets the range box -as rectangle- that contains entire shape.
        /// </summary>
        /// <returns>ShapeBounds object.</returns>
        ShapeBounds GetBounds();

    }

    /// <summary>
    /// Bounding rectangle for shapes.
    /// </summary>
    public record ShapeBounds(double MinX, double MinY, double MaxX, double MaxY)
    {
        public double Width => MaxX - MinX; 
        public double Height => MaxY - MinY;

        /// <summary>
        /// Returns string representation for display.
        /// </summary>
        public override string ToString() => $"({MinX:F2}, {MinY:F2}) to ({MaxX:F2}, {MaxY:F2})";
    }

    /// <summary>
    /// Enumeration for all supported shape types.
    /// </summary>
    public enum ShapeType
    {
        Line,
        Circle,
        Triangle
    }
}