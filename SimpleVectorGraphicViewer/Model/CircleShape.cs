namespace SimpleVectorGraphicViewer.Model
{
    /// <summary>
    /// Circle shape record. 
    /// </summary>
    /// <param name="Center">Center point record in 2D space.</param>
    /// <param name="Radius">Radius of the circle.</param>
    /// <param name="Color">Color of the circle in ARGB format.</param>
    /// <param name="Filled">Whether the circle shape is filled.</param>
    public record CircleShape(Point2D Center, double Radius, ColorArgb Color, bool Filled = false) : IShape
    {
        public ShapeType Type => ShapeType.Circle;

        public ShapeBounds GetBounds()
        {
            var minX = Center.X - Radius;
            var maxX = Center.X + Radius;
            var minY = Center.Y - Radius;
            var maxY = Center.Y + Radius; 

            return new ShapeBounds(minX, minY, maxX, maxY);
        }
    }
}