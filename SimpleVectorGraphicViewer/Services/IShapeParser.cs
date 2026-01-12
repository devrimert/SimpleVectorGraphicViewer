using SimpleVectorGraphicViewer.Model;

namespace SimpleVectorGraphicViewer.Services
{
    /// <summary>
    /// Interface for shape file parsers.
    /// Allows extensibility for different file formats (JSON, XML, CSV, etc.)
    /// </summary>
    public interface IShapeParser
    {
        /// <summary>
        /// Loads shapes from a file.
        /// </summary>
        /// <param name="filePath">Path to the file</param>
        /// <returns>List of parsed shapes</returns>
        List<IShape> LoadShapes(string filePath);

        /// <summary>
        /// Gets the file extension this parser supports (e.g., ".json", ".xml")
        /// </summary>
        string SupportedExtension { get; }
    }
}