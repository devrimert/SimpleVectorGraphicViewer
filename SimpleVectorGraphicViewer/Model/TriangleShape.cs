namespace SimpleVectorGraphicViewer.Model
{
    /// <summary>
    /// Triangle shape record.
    /// </summary>
    /// <param name="A">First of the three 2D space points of the triangle.</param>
    /// <param name="B">Second of the three 2D space points of the triangle.</param>
    /// <param name="C">Third of the three 2D space points of the triangle.</param>
    /// <param name="Color">Color of the triangle shape in ARGB format.</param>
    /// <param name="Filled">Whether the triangle shape is filled.</param>
    public record TriangleShape(Point2D A, Point2D B, Point2D C, ColorArgb Color, bool Filled = false) : IShape
    {
        public ShapeType Type => ShapeType.Triangle;

        public ShapeBounds GetBounds()
        {
            var minX = Math.Min(A.X, Math.Min(B.X, C.X));
            var maxX = Math.Max(A.X, Math.Max(B.X, C.X));
            var minY = Math.Min(A.Y, Math.Min(B.Y, C.Y));
            var maxY = Math.Max(A.Y, Math.Max(B.Y, C.Y));

            return new ShapeBounds(minX, minY, maxX, maxY);
        }
    }
}