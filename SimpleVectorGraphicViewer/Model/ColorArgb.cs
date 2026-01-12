namespace SimpleVectorGraphicViewer.Model
{
    /// <summary>
    /// ARGB color record.
    /// </summary>
    /// <param name="A">Alpha value. (0,255)</param>
    /// <param name="R">Red value. (0,255)</param>
    /// <param name="G">Green value. (0,255)</param>
    /// <param name="B">Blue value. (0,255)</param>
    public record ColorArgb(byte A, byte R, byte G, byte B)
    {
        /// <summary>
        /// Returns string value in format "A; R; G; B".
        /// </summary>
        public override string ToString() => $"{A}; {R}; {G}; {B}";

        /// <summary>
        /// Returns formatted display string with hex notation.
        /// </summary>
        public string DisplayString => $"#{R:X2}{G:X2}{B:X2} (A={A})";
    }
}