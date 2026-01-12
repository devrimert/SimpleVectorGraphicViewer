namespace SimpleVectorGraphicViewer.Model
{
    /// <summary>
    /// Point info in 2D space.
    /// </summary>
    /// <param name="X">X Coordinate</param>
    /// <param name="Y">Y Coordinate</param>
    public record Point2D(double X, double Y)
    {
        /// <summary>
        /// Calculates euclidean distance between this point and another point. Can be used for the Hit Test
        /// </summary>
        public double DistanceTo(Point2D other)
        {
            var dx = X - other.X;
            var dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// Returns string value in format "(X, Y)" with 2 decimals.
        /// </summary>
        public override string ToString() => $"({X:F2}, {Y:F2})";
    }
}
