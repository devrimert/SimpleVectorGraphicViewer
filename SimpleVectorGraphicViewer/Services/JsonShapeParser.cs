using SimpleVectorGraphicViewer.Model;
using System.IO;
using System.Text.Json;

namespace SimpleVectorGraphicViewer.Services
{
    /// <summary>
    /// Parses JSON files and deserializes them into Shape objects.
    /// Supports: Line, Circle, Triangle
    /// </summary>
    public class JsonShapeParser : IShapeParser
    {
        public string SupportedExtension => ".json";

        /// <summary>
        /// Loads shapes from a JSON file.
        /// </summary>
        public List<IShape> LoadShapes(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var json = File.ReadAllText(filePath);
            var shapes = new List<IShape>();

            try
            {
                var elements = JsonSerializer.Deserialize<JsonElement[]>(json);

                if (elements == null || elements.Length == 0)
                    return shapes;

                foreach (var element in elements)
                {
                    try
                    {
                        var shape = ParseShape(element);
                        if (shape != null)
                            shapes.Add(shape);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Warning: Could not parse shape - {ex.Message}");
                    }
                }
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Invalid JSON format: {ex.Message}", ex);
            }

            return shapes;
        }

        private static IShape ParseShape(JsonElement element)
        {
            var type = element.GetProperty("type").GetString()?.ToLower();
            var colorStr = element.GetProperty("color").GetString();
            if (string.IsNullOrEmpty(colorStr))
                throw new JsonException("Missing or empty 'color' property");
            var color = ParseColor(colorStr);

            return type switch
            {
                "line" => ParseLine(element, color),
                "circle" => ParseCircle(element, color),
                "triangle" => ParseTriangle(element, color),
                _ => throw new ArgumentException($"Unknown shape type: {type}")
            };
        }

        private static LineShape ParseLine(JsonElement element, ColorArgb color)
        {
            var aStr = element.GetProperty("a").GetString();
            if (string.IsNullOrEmpty(aStr))
                throw new JsonException("Missing or empty 'a' property of a line.");
            var bStr = element.GetProperty("b").GetString();
            if (string.IsNullOrEmpty(bStr))
                throw new JsonException("Missing or empty 'b' property of a line.");

            var a = ParsePoint(aStr);
            var b = ParsePoint(bStr);

            return new LineShape(a, b, color);
        }

        private static CircleShape ParseCircle(JsonElement element, ColorArgb color)
        {
            var centerStr = element.GetProperty("center").GetString();
            if (string.IsNullOrEmpty(centerStr))
                throw new JsonException("Missing or empty 'center' property of a circle.");
            var radius = element.GetProperty("radius").GetDouble();
            var filled = element.TryGetProperty("filled", out var filledProp)
                ? filledProp.GetBoolean()
                : false;

            var center = ParsePoint(centerStr);

            return new CircleShape(center, radius, color, filled);
        }

        private static TriangleShape ParseTriangle(JsonElement element, ColorArgb color)
        {
            var aStr = element.GetProperty("a").GetString();
            if (string.IsNullOrEmpty(aStr))
                throw new JsonException("Missing or empty 'a' property of a triangle.");
            var bStr = element.GetProperty("b").GetString();
            if (string.IsNullOrEmpty(bStr))
                throw new JsonException("Missing or empty 'b' property of a triangle.");
            var cStr = element.GetProperty("c").GetString();
            if (string.IsNullOrEmpty(cStr))
                throw new JsonException("Missing or empty 'c' property of a triangle.");
            var filled = element.TryGetProperty("filled", out var filledProp)
                ? filledProp.GetBoolean()
                : false;

            var a = ParsePoint(aStr);
            var b = ParsePoint(bStr);
            var c = ParsePoint(cStr);

            return new TriangleShape(a, b, c, color, filled);
        }

        private static Point2D ParsePoint(string coordStr)
        {
            var parts = coordStr.Split(';');
            if (parts.Length != 2)
                throw new FormatException($"Invalid coordinate format: {coordStr}");

            var xStr = parts[0].Trim().Replace(',', '.');
            var yStr = parts[1].Trim().Replace(',', '.');

            if (!double.TryParse(xStr, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var x))
                throw new FormatException($"Invalid X coordinate: {xStr}");

            if (!double.TryParse(yStr, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var y))
                throw new FormatException($"Invalid Y coordinate: {yStr}");

            return new Point2D(x, y);
        }

        private static ColorArgb ParseColor(string colorStr)
        {
            var parts = colorStr.Split(';');
            if (parts.Length != 4)
                throw new FormatException($"Invalid color format: {colorStr}");

            if (!byte.TryParse(parts[0].Trim(), out var a))
                throw new FormatException($"Invalid Alpha value: {parts[0]}");
            if (!byte.TryParse(parts[1].Trim(), out var r))
                throw new FormatException($"Invalid Red value: {parts[1]}");
            if (!byte.TryParse(parts[2].Trim(), out var g))
                throw new FormatException($"Invalid Green value: {parts[2]}");
            if (!byte.TryParse(parts[3].Trim(), out var b))
                throw new FormatException($"Invalid Blue value: {parts[3]}");

            return new ColorArgb(a, r, g, b);
        }
    }
}
