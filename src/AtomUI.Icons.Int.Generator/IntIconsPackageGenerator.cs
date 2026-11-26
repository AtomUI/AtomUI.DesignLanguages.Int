using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AtomUI.Controls;
using AtomUI.Media;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Headless;
using Avalonia.Media;

namespace AtomUI.Icons.Int.Generator;

public sealed class IntIconsPackageGenerator : DefaultIconPackageGenerator
{
    private readonly IReadOnlyList<Regex> _brandDenylistPatterns;
    private readonly string _galleryRepoOutputPath;

    public IntIconsPackageGenerator(
        string sourcePath,
        string targetPath,
        string galleryRepoOutputPath,
        IReadOnlyList<Regex> brandDenylistPatterns)
        : base(sourcePath, targetPath)
    {
        PackageName = "Int";
        PackageNamespace = "AtomUI.Icons.Int";
        _galleryRepoOutputPath = galleryRepoOutputPath;
        _brandDenylistPatterns = brandDenylistPatterns;
    }

    public static async Task<int> Main(string[] args)
    {
        try
        {
            SetupAvalonia();
            var repoRoot = FindRepoRoot(Directory.GetCurrentDirectory());
            var targetProjectPath = Path.Combine(repoRoot, "src", "AtomUI.Icons.Int");
            var generatorProjectPath = Path.Combine(repoRoot, "src", "AtomUI.Icons.Int.Generator");
            var sourcePath = Path.Combine(generatorProjectPath, "Assets");
            var denylistPath = Path.Combine(generatorProjectPath, "brand-denylist.json");
            var galleryRepoOutputPath = Path.Combine(repoRoot, "gallery", "IntGallery", "Models", "IconInfoRepository.g.cs");

            var denylist = LoadBrandDenylist(denylistPath);
            var generator = new IntIconsPackageGenerator(sourcePath, targetProjectPath, galleryRepoOutputPath, denylist);
            await generator.GenerateAsync();
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Generate error: {e.Message}");
#if DEBUG
            throw;
#else
            return 1;
#endif
        }
    }

    private static string FindRepoRoot(string startDir)
    {
        var dir = new DirectoryInfo(startDir);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "AtomUI.DesignLanguages.Int.slnx")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        return Path.GetFullPath(Path.Combine(startDir, "../../../../.."));
    }

    private static IReadOnlyList<Regex> LoadBrandDenylist(string denylistPath)
    {
        if (!File.Exists(denylistPath))
        {
            return [];
        }

        using var doc = JsonDocument.Parse(File.ReadAllText(denylistPath));
        if (!doc.RootElement.TryGetProperty("excludedNamePatterns", out var array))
        {
            return [];
        }

        var patterns = new List<Regex>();
        foreach (var item in array.EnumerateArray())
        {
            var raw = item.GetString();
            if (!string.IsNullOrWhiteSpace(raw))
            {
                patterns.Add(new Regex(raw, RegexOptions.IgnoreCase | RegexOptions.Compiled));
            }
        }
        return patterns;
    }

    private bool IsBrandDenied(string rawBaseName)
    {
        return _brandDenylistPatterns.Any(pattern => pattern.IsMatch(rawBaseName));
    }

    private static void SetupAvalonia()
    {
        AppBuilder.Configure<GeneratorApplication>()
                  .UseHeadless(new AvaloniaHeadlessPlatformOptions())
                  .SetupWithLifetime(new ClassicDesktopStyleApplicationLifetime());
        SynchronizationContext.SetSynchronizationContext(null);
    }

    protected override IEnumerable<IconFileInfo> ScanIconFilesRecursively(string sourcePath)
    {
        if (!Directory.Exists(sourcePath))
        {
            yield break;
        }

        foreach (var categoryDir in Directory.EnumerateDirectories(sourcePath).OrderBy(Path.GetFileName, StringComparer.Ordinal))
        {
            var categoryName = NormalizeCategory(Path.GetFileName(categoryDir));
            foreach (var svgFilePath in Directory.EnumerateFiles(categoryDir, "*.svg", SearchOption.AllDirectories)
                                                 .OrderBy(path => path, StringComparer.Ordinal))
            {
                var rawBaseName = Path.GetFileNameWithoutExtension(svgFilePath);
                if (IsBrandDenied(rawBaseName))
                {
                    continue;
                }

                var themeDirName = Path.GetFileName(Path.GetDirectoryName(svgFilePath)) ?? string.Empty;
                var themeType = ResolveThemeType(themeDirName, rawBaseName);
                var cleanedBaseName = Regex.Replace(rawBaseName, @"(_dark|@14x14|@20x20)$", string.Empty, RegexOptions.IgnoreCase);
                var sizeSuffix = rawBaseName.Contains("@20x20", StringComparison.OrdinalIgnoreCase)
                    ? "20"
                    : rawBaseName.Contains("@14x14", StringComparison.OrdinalIgnoreCase)
                        ? "14"
                        : string.Empty;

                var identifier = categoryName + ToPascalCase(cleanedBaseName) + sizeSuffix;
                yield return new IconFileInfo
                {
                    Category = categoryName,
                    Name = identifier,
                    FilePath = svgFilePath,
                    ThemeType = themeType
                };
            }
        }
    }

    private static IconThemeType ResolveThemeType(string dirName, string fileName)
    {
        if (dirName.Equals("filled", StringComparison.OrdinalIgnoreCase))
        {
            return IconThemeType.Filled;
        }
        if (dirName.Equals("twotone", StringComparison.OrdinalIgnoreCase))
        {
            return IconThemeType.TwoTone;
        }
        if (dirName.Equals("multicolor", StringComparison.OrdinalIgnoreCase))
        {
            return IconThemeType.MultiColor;
        }
        if (dirName.Equals("rounded", StringComparison.OrdinalIgnoreCase))
        {
            return IconThemeType.Rounded;
        }
        if (dirName.Equals("sharp", StringComparison.OrdinalIgnoreCase))
        {
            return IconThemeType.Sharp;
        }
        if (fileName.EndsWith("_dark", StringComparison.OrdinalIgnoreCase))
        {
            return IconThemeType.Filled;
        }
        return IconThemeType.Outlined;
    }

    protected override async Task GenerateIconPackageClass(IconFileInfo iconFileInfo, Stream output)
    {
        var sourceText = new StringBuilder();
        sourceText.AppendLine("// This code is auto generated. Do not modify.");
        sourceText.AppendLine();
        sourceText.AppendLine("using System.Collections.Generic;");
        sourceText.AppendLine("using Avalonia;");
        sourceText.AppendLine("using Avalonia.Media;");
        sourceText.AppendLine("using AtomUI.Controls;");
        sourceText.AppendLine($"namespace {PackageNamespace};");
        sourceText.AppendLine();

        var svgSource = await File.ReadAllTextAsync(iconFileInfo.FilePath);
        var svgParsedInfo = SvgParser.Parse(svgSource);
        var viewBox = svgParsedInfo.ViewBox;
        var viewBoxRect = new Rect(viewBox.X, viewBox.Y, viewBox.Width, viewBox.Height);
        var geometryBounds = CalculateGeometryBounds(svgParsedInfo);
        var zoomMatrix = CalculateZoomToFit(viewBoxRect, geometryBounds);
        var className = $"{iconFileInfo.Name}{iconFileInfo.ThemeType}";

        sourceText.AppendLine($"public class {className} : IntIcon");
        sourceText.AppendLine("{");
        sourceText.AppendLine($"    public {className}()");
        sourceText.AppendLine("    {");
        sourceText.AppendLine($"        IconTheme = IconThemeType.{iconFileInfo.ThemeType};");
        sourceText.AppendLine($"        ViewBox = {FormatRect(viewBoxRect)};");
        sourceText.AppendLine("    }");
        sourceText.AppendLine();
        sourceText.AppendLine("    internal override bool HasGeneratedGeometryMetadata => true;");
        sourceText.AppendLine($"    internal override Rect GeneratedViewBox => {FormatRect(viewBoxRect)};");
        sourceText.AppendLine($"    internal override Rect GeneratedGeometryBounds => {FormatRect(geometryBounds)};");
        sourceText.AppendLine($"    internal override Matrix GeneratedZoomMatrix => {FormatMatrix(zoomMatrix)};");
        sourceText.AppendLine();
        sourceText.AppendLine("    private static readonly DrawingInstruction[] StaticInstructions = [");

        var effectiveElements = svgParsedInfo.GraphicElements
            .Where(e => !(e.FillColor == "none" && string.IsNullOrEmpty(e.StrokeColor)))
            .ToList();

        foreach (var graphicElement in effectiveElements)
        {
            if (graphicElement is RectElement rectElement)
            {
                sourceText.AppendLine("        new RectDrawingInstruction()");
                sourceText.AppendLine("        {");
                GenerateCommonProperties(iconFileInfo.ThemeType, rectElement, effectiveElements.Count, sourceText);
                sourceText.AppendLine($"            Rect = new Rect({FormatDouble(rectElement.X)}, {FormatDouble(rectElement.Y)}, {FormatDouble(rectElement.Width)}, {FormatDouble(rectElement.Height)}),");
                sourceText.AppendLine($"            RadiusX = {FormatDouble(rectElement.RadiusX)},");
                sourceText.AppendLine($"            RadiusY = {FormatDouble(rectElement.RadiusY)},");
                if (!string.IsNullOrEmpty(rectElement.Transform))
                {
                    sourceText.AppendLine($"            Transform = {FormatMatrix(TransformParser.Parse(rectElement.Transform).Value)},");
                }
                sourceText.AppendLine("        },");
            }
            else if (graphicElement is CircleElement circleElement)
            {
                sourceText.AppendLine("        new CircleDrawingInstruction()");
                sourceText.AppendLine("        {");
                GenerateCommonProperties(iconFileInfo.ThemeType, circleElement, effectiveElements.Count, sourceText);
                sourceText.AppendLine($"            Center = new Avalonia.Point({FormatDouble(circleElement.CenterX)}, {FormatDouble(circleElement.CenterY)}),");
                sourceText.AppendLine($"            Radius = {FormatDouble(circleElement.Radius)},");
                sourceText.AppendLine("        },");
            }
            else if (graphicElement is EllipseElement ellipseElement)
            {
                sourceText.AppendLine("        new EllipseDrawingInstruction()");
                sourceText.AppendLine("        {");
                GenerateCommonProperties(iconFileInfo.ThemeType, ellipseElement, effectiveElements.Count, sourceText);
                sourceText.AppendLine($"            Center = new Avalonia.Point({FormatDouble(ellipseElement.CenterX)}, {FormatDouble(ellipseElement.CenterY)}),");
                sourceText.AppendLine($"            RadiusX = {FormatDouble(ellipseElement.RadiusX)},");
                sourceText.AppendLine($"            RadiusY = {FormatDouble(ellipseElement.RadiusY)},");
                sourceText.AppendLine("        },");
            }
            else if (graphicElement is LineElement lineElement)
            {
                sourceText.AppendLine("        new LineDrawingInstruction()");
                sourceText.AppendLine("        {");
                GenerateCommonProperties(iconFileInfo.ThemeType, lineElement, effectiveElements.Count, sourceText);
                sourceText.AppendLine($"            StartPoint = new Avalonia.Point({FormatDouble(lineElement.X1)}, {FormatDouble(lineElement.Y1)}),");
                sourceText.AppendLine($"            EndPoint = new Avalonia.Point({FormatDouble(lineElement.X2)}, {FormatDouble(lineElement.Y2)}),");
                sourceText.AppendLine("        },");
            }
            else if (graphicElement is PolygonElement polygonElement)
            {
                var points = polygonElement.Points.Select(point => $"new Avalonia.Point({FormatDouble(point.X)}, {FormatDouble(point.Y)})");
                sourceText.AppendLine("        new PolygonDrawingInstruction()");
                sourceText.AppendLine("        {");
                GenerateCommonProperties(iconFileInfo.ThemeType, polygonElement, effectiveElements.Count, sourceText);
                sourceText.AppendLine($"            Points = [{string.Join(", ", points)}],");
                sourceText.AppendLine("        },");
            }
            else if (graphicElement is PolylineElement polylineElement)
            {
                var points = polylineElement.Points.Select(point => $"new Avalonia.Point({FormatDouble(point.X)}, {FormatDouble(point.Y)})");
                sourceText.AppendLine("        new PolylineDrawingInstruction()");
                sourceText.AppendLine("        {");
                GenerateCommonProperties(iconFileInfo.ThemeType, polylineElement, effectiveElements.Count, sourceText);
                sourceText.AppendLine($"            Points = [{string.Join(", ", points)}],");
                sourceText.AppendLine("        },");
            }
            else if (graphicElement is PathElement pathElement && !string.IsNullOrEmpty(pathElement.Data))
            {
                sourceText.AppendLine("        new PathDrawingInstruction()");
                sourceText.AppendLine("        {");
                GenerateCommonProperties(iconFileInfo.ThemeType, pathElement, effectiveElements.Count, sourceText);
                sourceText.AppendLine($"            Data = StreamGeometry.Parse(\"{pathElement.Data}\"),");
                if (!string.IsNullOrEmpty(pathElement.Transform))
                {
                    sourceText.AppendLine($"            Transform = {FormatMatrix(TransformParser.Parse(pathElement.Transform).Value)},");
                }
                sourceText.AppendLine("        },");
            }
        }

        sourceText.AppendLine("    ];");
        sourceText.AppendLine();
        sourceText.AppendLine("    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;");
        sourceText.AppendLine("}");
        sourceText.AppendLine();

        await output.WriteAsync(Encoding.UTF8.GetBytes(sourceText.ToString()));
    }

    private static void GenerateCommonProperties(
        IconThemeType themeType,
        SvgGraphicElement graphicElement,
        int graphicElementCount,
        StringBuilder output)
    {
        output.AppendLine($"            Opacity = {FormatDouble(graphicElement.Opacity)},");
        var hasStroke = !string.IsNullOrEmpty(graphicElement.StrokeColor) && graphicElement.StrokeColor != "none";
        var hasFill = !string.Equals(graphicElement.FillColor, "none", StringComparison.OrdinalIgnoreCase);

        if (hasStroke && !hasFill)
        {
            output.AppendLine("            StrokeBrush = IconBrushType.Stroke,");
            output.AppendLine("            IsStrokeEnabled = true,");
            output.AppendLine("            IsStrokeWidthCustomizable = true,");
            output.AppendLine("            IsStrokeLinecapCustomizable = true,");
            output.AppendLine("            IsStrokeLinejoinCustomizable = true,");
            return;
        }

        if (themeType == IconThemeType.Filled)
        {
            output.AppendLine("            FillBrush = IconBrushType.Fill,");
        }
        else if (themeType == IconThemeType.TwoTone)
        {
            output.AppendLine(graphicElementCount > 1 && graphicElement.Opacity < 1.0
                ? "            FillBrush = IconBrushType.Fill,"
                : "            FillBrush = IconBrushType.Stroke,");
        }
        else
        {
            output.AppendLine("            FillBrush = IconBrushType.Stroke,");
        }
    }

    protected override async Task GenerateIconPackageClassesAsync()
    {
        await base.GenerateIconPackageClassesAsync();
        await GenerateIconRepositoryClassAsync();
    }

    private async Task GenerateIconRepositoryClassAsync()
    {
        var directory = Path.GetDirectoryName(_galleryRepoOutputPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var sourceText = new StringBuilder();
        sourceText.AppendLine("// This code is auto generated. Do not modify.");
        sourceText.AppendLine("#nullable enable");
        sourceText.AppendLine();
        sourceText.AppendLine("using System.Collections.Generic;");
        sourceText.AppendLine("using AtomUI.Controls;");
        sourceText.AppendLine();
        sourceText.AppendLine("namespace IntGallery.Models;");
        sourceText.AppendLine();
        sourceText.AppendLine("public partial class IconInfoRepository");
        sourceText.AppendLine("{");
        sourceText.AppendLine("    public IconInfoRepository()");
        sourceText.AppendLine("    {");

        var categoryGroups = IconFiles
            .GroupBy(icon => icon.Category!)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .ToList();

        sourceText.AppendLine("        Categories = [");
        foreach (var group in categoryGroups)
        {
            sourceText.AppendLine($"            \"{group.Key}\",");
        }
        sourceText.AppendLine("        ];");
        sourceText.AppendLine("    }");
        sourceText.AppendLine();
        sourceText.AppendLine("    protected partial List<IconInfo> CreateIconInfos(string? category, IconThemeType iconTheme)");
        sourceText.AppendLine("    {");
        sourceText.AppendLine("        return category switch");
        sourceText.AppendLine("        {");
        foreach (var group in categoryGroups)
        {
            sourceText.AppendLine($"            \"{group.Key}\" => Create{ToIdentifierPart(group.Key)}IconInfos(iconTheme),");
        }
        sourceText.AppendLine("            _ => []");
        sourceText.AppendLine("        };");
        sourceText.AppendLine("    }");

        foreach (var group in categoryGroups)
        {
            var catId = ToIdentifierPart(group.Key);
            sourceText.AppendLine();
            sourceText.AppendLine($"    private static List<IconInfo> Create{catId}IconInfos(IconThemeType iconTheme)");
            sourceText.AppendLine("    {");
            sourceText.AppendLine("        return iconTheme switch");
            sourceText.AppendLine("        {");
            foreach (var themeGroup in group.GroupBy(i => i.ThemeType).OrderBy(g => g.Key))
            {
                sourceText.AppendLine($"            IconThemeType.{themeGroup.Key} => Create{catId}{themeGroup.Key}IconInfos(),");
            }
            sourceText.AppendLine("            _ => []");
            sourceText.AppendLine("        };");
            sourceText.AppendLine("    }");

            foreach (var themeGroup in group.GroupBy(i => i.ThemeType).OrderBy(g => g.Key))
            {
                sourceText.AppendLine();
                sourceText.AppendLine($"    private static List<IconInfo> Create{catId}{themeGroup.Key}IconInfos()");
                sourceText.AppendLine("    {");
                sourceText.AppendLine("        return [");
                foreach (var icon in themeGroup.OrderBy(i => i.Name, StringComparer.Ordinal))
                {
                    var fullName = $"{icon.Name}{icon.ThemeType}";
                    sourceText.AppendLine("            new IconInfo {");
                    sourceText.AppendLine($"                Name = \"{fullName}\",");
                    sourceText.AppendLine($"                Category = \"{icon.Category}\",");
                    sourceText.AppendLine($"                ThemeType = IconThemeType.{icon.ThemeType},");
                    sourceText.AppendLine($"                IconType = typeof(AtomUI.Icons.Int.{fullName}),");
                    sourceText.AppendLine($"                Creator = () => new AtomUI.Icons.Int.{fullName}()");
                    sourceText.AppendLine("            },");
                }
                sourceText.AppendLine("        ];");
                sourceText.AppendLine("    }");
            }
        }

        sourceText.AppendLine("}");
        await File.WriteAllTextAsync(_galleryRepoOutputPath, sourceText.ToString(), Encoding.UTF8);
    }

    private static Rect CalculateGeometryBounds(SvgParsedInfo svgParsedInfo)
    {
        var group = new GeometryGroup();
        foreach (var graphicElement in svgParsedInfo.GraphicElements)
        {
            var geometry = BuildGeometry(graphicElement);
            if (geometry is null)
            {
                continue;
            }
            if ((graphicElement is RectElement or PathElement) && !string.IsNullOrEmpty(graphicElement.Transform))
            {
                geometry.Transform = new MatrixTransform(TransformParser.Parse(graphicElement.Transform).Value);
            }
            group.Children.Add(geometry);
        }

        return group.Bounds;
    }

    private static Geometry? BuildGeometry(SvgGraphicElement graphicElement)
    {
        return graphicElement switch
        {
            RectElement rectElement => new RectangleGeometry(
                new Rect(rectElement.X, rectElement.Y, rectElement.Width, rectElement.Height),
                rectElement.RadiusX,
                rectElement.RadiusY),
            CircleElement circleElement => new EllipseGeometry
            {
                Center = new Point(circleElement.CenterX, circleElement.CenterY),
                RadiusX = circleElement.Radius,
                RadiusY = circleElement.Radius
            },
            EllipseElement ellipseElement => new EllipseGeometry
            {
                Center = new Point(ellipseElement.CenterX, ellipseElement.CenterY),
                RadiusX = ellipseElement.RadiusX,
                RadiusY = ellipseElement.RadiusY
            },
            LineElement lineElement => new LineGeometry
            {
                StartPoint = new Point(lineElement.X1, lineElement.Y1),
                EndPoint = new Point(lineElement.X2, lineElement.Y2)
            },
            PolygonElement polygonElement => new PolylineGeometry
            {
                Points = polygonElement.Points.Select(point => new Point(point.X, point.Y)).ToArray(),
                IsFilled = true
            },
            PolylineElement polylineElement => new PolylineGeometry
            {
                Points = polylineElement.Points.Select(point => new Point(point.X, point.Y)).ToArray(),
                IsFilled = false
            },
            PathElement pathElement when !string.IsNullOrEmpty(pathElement.Data) => StreamGeometry.Parse(pathElement.Data),
            _ => null
        };
    }

    private static Matrix CalculateZoomToFit(Rect viewbox, Rect iconBounds)
    {
        if (iconBounds.Width <= 0 && iconBounds.Height <= 0)
        {
            return Matrix.Identity;
        }

        var viewboxCenter = new Point(viewbox.Left + viewbox.Width / 2, viewbox.Top + viewbox.Height / 2);
        var minDelta = Math.Min(
            Math.Min(iconBounds.Left - viewbox.Left, viewbox.Right - iconBounds.Right),
            Math.Min(iconBounds.Top - viewbox.Top, viewbox.Bottom - iconBounds.Bottom)) / 2;

        var maxScale = double.MaxValue;
        TryClamp(viewbox.Left - viewboxCenter.X, iconBounds.Left - viewboxCenter.X - minDelta, ref maxScale);
        TryClamp(viewbox.Right - viewboxCenter.X, iconBounds.Right - viewboxCenter.X - minDelta, ref maxScale);
        TryClamp(viewbox.Top - viewboxCenter.Y, iconBounds.Top - viewboxCenter.Y - minDelta, ref maxScale);
        TryClamp(viewbox.Bottom - viewboxCenter.Y, iconBounds.Bottom - viewboxCenter.Y - minDelta, ref maxScale);

        if (maxScale > 1000 || maxScale <= 0)
        {
            maxScale = 1.0;
        }

        var transform = Matrix.Identity;
        transform *= Matrix.CreateTranslation(-viewboxCenter.X, -viewboxCenter.Y);
        transform *= Matrix.CreateScale(maxScale, maxScale);
        transform *= Matrix.CreateTranslation(viewboxCenter.X, viewboxCenter.Y);
        return transform;
    }

    private static void TryClamp(double viewboxDist, double iconDist, ref double maxScale)
    {
        if (Math.Abs(iconDist) <= 0.0001)
        {
            return;
        }
        var scale = viewboxDist / iconDist;
        if (scale > 0 && scale < maxScale)
        {
            maxScale = scale;
        }
    }

    private static string NormalizeCategory(string dirName) => ToPascalCase(dirName);

    private static string ToPascalCase(string raw)
    {
        var parts = Regex.Split(raw, @"[^a-zA-Z0-9]+")
                         .Where(p => !string.IsNullOrEmpty(p));
        return string.Concat(parts.Select(p => char.ToUpperInvariant(p[0]) + p[1..]));
    }

    private static string ToIdentifierPart(string value) => Regex.Replace(value, @"[^a-zA-Z0-9_]", string.Empty);

    private static string FormatRect(Rect rect) =>
        $"new Rect({FormatDouble(rect.X)}, {FormatDouble(rect.Y)}, {FormatDouble(rect.Width)}, {FormatDouble(rect.Height)})";

    private static string FormatMatrix(Matrix matrix) =>
        $"new Matrix({FormatDouble(matrix.M11)}, {FormatDouble(matrix.M12)}, {FormatDouble(matrix.M21)}, {FormatDouble(matrix.M22)}, {FormatDouble(matrix.M31)}, {FormatDouble(matrix.M32)})";

    private static string FormatDouble(double value)
    {
        if (Math.Abs(value) < 1e-12)
        {
            value = 0;
        }
        return value.ToString("G17", CultureInfo.InvariantCulture);
    }

    private sealed class GeneratorApplication : Application;
}
