namespace SimpleVectorGraphicViewer.Model
{
    /// <summary>
    /// Line shape record.
    /// </summary>
    /// <param name="Start">Start point of the line.</param>
    /// <param name="End">End point of the line.</param>
    /// <param name="Color">Color of the line in ARGB format.</param>
    public record LineShape(Point2D Start, Point2D End, ColorArgb Color) : IShape
    {
        public ShapeType Type => ShapeType.Line;

        public bool Filled => false; // Stroke object. Naturally false.

        public ShapeBounds GetBounds()
        {
            var minX = Math.Min(Start.X, End.X);
            var maxX = Math.Max(Start.X, End.X);
            var minY = Math.Min(Start.Y, End.Y);
            var maxY = Math.Max(Start.Y, End.Y);

            return new ShapeBounds(minX, minY, maxX, maxY);
        }
    }
}