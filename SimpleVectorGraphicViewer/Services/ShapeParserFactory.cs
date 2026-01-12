using System.IO;

namespace SimpleVectorGraphicViewer.Services
{
    /// <summary>
    /// Factory for creating appropriate shape parser based on file extension or connection string. (possible future SQL, XML, CSV inputs)
    /// </summary>
    public class ShapeParserFactory
    {
        /// <summary>
        /// Creates a parser instance based on file extension.
        /// </summary>
        /// <param name="filePath">Path to the file</param>
        /// <returns>Appropriate IShapeParser implementation</returns>
        /// <exception cref="ArgumentException">If file format is not supported</exception>
        public static IShapeParser CreateParser(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();

            return extension switch
            {
                ".json" => new JsonShapeParser(),
                _ => throw new ArgumentException($"Unsupported file format: {extension}. " + $"Supported formats: .json")
            };
        }
    }
}