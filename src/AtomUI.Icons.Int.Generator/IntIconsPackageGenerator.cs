using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Headless;
using Avalonia.Media;

namespace AtomUI.Icons.Int.Generator;

public sealed class IntIconsPackageGenerator
{
    private const string PackageName = "Int";
    private const string PackageNamespace = "AtomUI.Icons.Int";
    private const int ChunkSize = 64;

    private static readonly Regex UrlRefRegex = new(@"url\(\s*#([^)\s]+)\s*\)", RegexOptions.Compiled);
    private static readonly Regex TransformFuncRegex = new(@"([a-zA-Z]+)\s*\(([^)]*)\)", RegexOptions.Compiled);
    private static readonly Regex NumberRegex = new(@"[-+]?(?:\d+\.?\d*|\.\d+)(?:[eE][-+]?\d+)?", RegexOptions.Compiled);
    private static readonly Regex CssRuleRegex = new(@"([^{}]+)\{([^{}]+)\}", RegexOptions.Compiled);

    private readonly string _assetsPath;
    private readonly string _targetProjectPath;
    private readonly string _galleryRepoOutputPath;
    private readonly IReadOnlyList<Regex> _brandDenylistPatterns;

    public IntIconsPackageGenerator(
        string assetsPath,
        string targetProjectPath,
        string galleryRepoOutputPath,
        IReadOnlyList<Regex> brandDenylistPatterns)
    {
        _assetsPath = assetsPath;
        _targetProjectPath = targetProjectPath;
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
            var assetsPath = Path.Combine(generatorProjectPath, "Assets");
            var denylistPath = Path.Combine(generatorProjectPath, "brand-denylist.json");
            var galleryRepoOutputPath = Path.Combine(repoRoot, "gallery", "ThemeIntGallery", "Models", "IconInfoRepository.g.cs");

            var denylist = LoadBrandDenylist(denylistPath);
            var generator = new IntIconsPackageGenerator(assetsPath, targetProjectPath, galleryRepoOutputPath, denylist);
            await generator.GenerateAsync();
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Generate error: {e}");
            return 1;
        }
    }

    private static void SetupAvalonia()
    {
        AppBuilder.Configure<GeneratorApplication>()
                  .UseSkia()
                  .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                  .SetupWithLifetime(new ClassicDesktopStyleApplicationLifetime());
        SynchronizationContext.SetSynchronizationContext(null);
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
        var patterns = new List<Regex>();
        if (doc.RootElement.TryGetProperty("excludedNamePatterns", out var array))
        {
            foreach (var item in array.EnumerateArray())
            {
                var raw = item.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    patterns.Add(new Regex(raw, RegexOptions.IgnoreCase | RegexOptions.Compiled));
                }
            }
        }
        return patterns;
    }

    private bool IsBrandDenied(ManifestIconEntry entry)
    {
        if (entry.UpstreamSet.Equals("LLMIcons", StringComparison.OrdinalIgnoreCase) &&
            (entry.UpstreamSection.Contains("rebranding", StringComparison.OrdinalIgnoreCase) ||
             entry.UpstreamName.StartsWith("Logo", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        if (entry.UpstreamSet.Equals("MpsIcons57", StringComparison.OrdinalIgnoreCase) &&
            entry.UpstreamName.Equals("MPS", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return _brandDenylistPatterns.Any(pattern => pattern.IsMatch(entry.UpstreamName));
    }

    public async Task GenerateAsync()
    {
        var manifestPath = Path.Combine(_assetsPath, "catalog-manifest.json");
        if (!File.Exists(manifestPath))
        {
            throw new FileNotFoundException($"Missing catalog manifest: {manifestPath}");
        }

        var entries = LoadManifest(manifestPath);
        var generated = new List<ParsedIconEntry>(entries.Count);
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var deniedCount = 0;

        foreach (var entry in entries)
        {
            if (IsBrandDenied(entry))
            {
                deniedCount++;
                continue;
            }

            if (!seenIds.Add(entry.Id))
            {
                throw new InvalidDataException($"Duplicate icon identifier detected: {entry.Id}");
            }

            var lightPath = Path.Combine(_assetsPath, entry.LightFile);
            var lightSvg = ParseSvgDocument(lightPath, entry.Id + " (Light)");
            ParsedSvgDoc? darkSvg = null;
            if (!string.IsNullOrEmpty(entry.DarkFile))
            {
                var darkPath = Path.Combine(_assetsPath, entry.DarkFile);
                if (File.Exists(darkPath))
                {
                    darkSvg = ParseSvgDocument(darkPath, entry.Id + " (Dark)");
                }
            }

            var isMonochrome = IsSingleNeutralColor(lightSvg) && (darkSvg is null || IsSingleNeutralColor(darkSvg));
            var lightBounds = ComputeVisualBounds(lightSvg);
            var centeredLightViewBox = ComputeCenteredViewBox(lightSvg.ViewBox, lightBounds);
            Rect? centeredDarkViewBox = null;
            if (darkSvg is not null)
            {
                var darkBounds = ComputeVisualBounds(darkSvg);
                var darkVb = ComputeCenteredViewBox(darkSvg.ViewBox, darkBounds);
                if (!darkVb.Equals(centeredLightViewBox))
                {
                    centeredDarkViewBox = darkVb;
                }
            }

            generated.Add(new ParsedIconEntry(
                entry.Id,
                entry.Category,
                entry.UpstreamSet,
                entry.UpstreamSection,
                entry.UpstreamName,
                lightSvg,
                darkSvg,
                isMonochrome,
                lightBounds,
                centeredLightViewBox,
                centeredDarkViewBox));
        }

        generated.Sort((a, b) =>
        {
            var c = string.CompareOrdinal(a.Category, b.Category);
            return c != 0 ? c : string.CompareOrdinal(a.Id, b.Id);
        });

        var generatedIconsDir = Path.Combine(_targetProjectPath, "GeneratedIcons");
        if (Directory.Exists(generatedIconsDir))
        {
            foreach (var oldFile in Directory.EnumerateFiles(generatedIconsDir, "*.g.cs"))
            {
                File.Delete(oldFile);
            }
        }
        else
        {
            Directory.CreateDirectory(generatedIconsDir);
        }

        await EmitIconKindEnumAsync(generatedIconsDir, generated);
        await EmitCategoryIconClassesAsync(generatedIconsDir, generated);
        await EmitIconProviderFactoryAsync(_targetProjectPath, generated);
        await EmitIconCatalogAsync(_targetProjectPath, generated);
        await EmitGalleryRepositoryAsync(_galleryRepoOutputPath, generated);

        var centeredCount = generated.Count(x => !x.CenteredLightViewBox.Equals(x.LightSvg.ViewBox));
        Console.WriteLine($"Generated {generated.Count} Int icons ({generated.Count(x => x.DarkSvg is not null)} with Dark variants, {generated.Count(x => x.IsMonochrome)} monochrome, {centeredCount} auto-centered, {deniedCount} brand-denied).");
    }

    private static List<ManifestIconEntry> LoadManifest(string path)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var list = new List<ManifestIconEntry>();
        foreach (var el in doc.RootElement.GetProperty("icons").EnumerateArray())
        {
            list.Add(new ManifestIconEntry(
                el.GetProperty("id").GetString()!,
                el.GetProperty("category").GetString()!,
                el.GetProperty("upstreamSet").GetString()!,
                el.GetProperty("upstreamSection").GetString()!,
                el.GetProperty("upstreamName").GetString()!,
                el.GetProperty("lightFile").GetString()!,
                el.TryGetProperty("darkFile", out var df) && df.ValueKind == JsonValueKind.String ? df.GetString() : null));
        }
        return list;
    }

    #region SVG Parser

    private static ParsedSvgDoc ParseSvgDocument(string filePath, string debugName)
    {
        var doc = XDocument.Load(filePath, LoadOptions.None);
        var root = doc.Root ?? throw new InvalidDataException($"{debugName}: missing <svg> root.");

        var widthAttr = ParseLength(root.Attribute("width")?.Value);
        var heightAttr = ParseLength(root.Attribute("height")?.Value);
        var viewBox = ParseViewBox(root.Attribute("viewBox")?.Value, widthAttr, heightAttr, debugName);

        var cssRules = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        var gradients = new Dictionary<string, ParsedGradient>(StringComparer.Ordinal);
        var clipDefs = new Dictionary<string, List<ParsedClipShape>>(StringComparer.Ordinal);
        var maskDefs = new Dictionary<string, List<ParsedClipShape>>(StringComparer.Ordinal);

        // Pass 1: collect <style>, <clipPath>, <mask>, <linearGradient>, <radialGradient> anywhere in document
        foreach (var el in root.Descendants())
        {
            var local = el.Name.LocalName;
            switch (local)
            {
                case "style":
                    ParseStyleBlock(el.Value, cssRules);
                    break;
                case "linearGradient":
                    if (el.Attribute("id")?.Value is { Length: > 0 } lgId)
                    {
                        gradients[lgId] = ParseLinearGradient(el);
                    }
                    break;
                case "radialGradient":
                    if (el.Attribute("id")?.Value is { Length: > 0 } rgId)
                    {
                        gradients[rgId] = ParseRadialGradient(el);
                    }
                    break;
                case "clipPath":
                    if (el.Attribute("id")?.Value is { Length: > 0 } cpId)
                    {
                        clipDefs[cpId] = ParseClipShapes(el, cssRules);
                    }
                    break;
                case "mask":
                    if (el.Attribute("id")?.Value is { Length: > 0 } maskId)
                    {
                        maskDefs[maskId] = ParseClipShapes(el, cssRules);
                    }
                    break;
            }
        }

        // Initial inherited context from <svg>
        var rootProps = CollectElementProperties(root, cssRules);
        var rootTransform = Matrix.Identity;
        if (rootProps.TryGetValue("transform", out var rootTfStr) && !string.IsNullOrWhiteSpace(rootTfStr))
        {
            // CSS/SVG2 transform on outer <svg> uses transform-origin: 50% 50% (center of viewBox)
            var cx = viewBox.X + viewBox.Width * 0.5;
            var cy = viewBox.Y + viewBox.Height * 0.5;
            rootTransform =
                Matrix.CreateTranslation(-cx, -cy) *
                ParseTransform(rootTfStr) *
                Matrix.CreateTranslation(cx, cy);
        }

        var initialState = new InheritedStyle
        {
            Fill = rootProps.TryGetValue("fill", out var rf) ? rf : "black",
            Stroke = rootProps.TryGetValue("stroke", out var rs) ? rs : "none",
            StrokeWidth = rootProps.TryGetValue("stroke-width", out var rsw) ? ParseDouble(rsw, 1.0) : 1.0,
            StrokeLineCap = rootProps.TryGetValue("stroke-linecap", out var rlc) ? rlc : "butt",
            StrokeLineJoin = rootProps.TryGetValue("stroke-linejoin", out var rlj) ? rlj : "miter",
            StrokeMiterLimit = rootProps.TryGetValue("stroke-miterlimit", out var rml) ? ParseDouble(rml, 4.0) : 4.0,
            FillRule = rootProps.TryGetValue("fill-rule", out var rfr) ? rfr : "nonzero",
            FillOpacity = rootProps.TryGetValue("fill-opacity", out var rfo) ? ParseDouble(rfo, 1.0) : 1.0,
            StrokeOpacity = rootProps.TryGetValue("stroke-opacity", out var rso) ? ParseDouble(rso, 1.0) : 1.0,
            Opacity = rootProps.TryGetValue("opacity", out var ro) ? ParseDouble(ro, 1.0) : 1.0,
            Transform = rootTransform
        };

        var layers = new List<ParsedLayer>();
        WalkElements(root, initialState, [], viewBox, cssRules, gradients, clipDefs, maskDefs, layers, debugName);

        return new ParsedSvgDoc(viewBox, layers);
    }

    private static void WalkElements(
        XElement container,
        InheritedStyle parentStyle,
        List<ParsedClipEntry> activeGroupClips,
        Rect viewBox,
        Dictionary<string, Dictionary<string, string>> cssRules,
        Dictionary<string, ParsedGradient> gradients,
        Dictionary<string, List<ParsedClipShape>> clipDefs,
        Dictionary<string, List<ParsedClipShape>> maskDefs,
        List<ParsedLayer> layers,
        string debugName)
    {
        foreach (var el in container.Elements())
        {
            var tag = el.Name.LocalName;
            if (tag is "defs" or "style" or "title" or "desc" or "metadata" or "clipPath" or "mask" or "linearGradient" or "radialGradient" or "filter")
            {
                continue;
            }

            var props = CollectElementProperties(el, cssRules);
            var localTransform = props.TryGetValue("transform", out var tfStr) ? ParseTransform(tfStr) : Matrix.Identity;
            // In Avalonia row-vector math, child transform applies first, then parent transform: child * parent
            var combinedTransform = localTransform.IsIdentity
                ? parentStyle.Transform
                : parentStyle.Transform.IsIdentity
                    ? localTransform
                    : localTransform * parentStyle.Transform;

            var style = new InheritedStyle
            {
                Fill = props.TryGetValue("fill", out var f) ? f : parentStyle.Fill,
                Stroke = props.TryGetValue("stroke", out var s) ? s : parentStyle.Stroke,
                StrokeWidth = props.TryGetValue("stroke-width", out var sw) ? ParseDouble(sw, parentStyle.StrokeWidth) : parentStyle.StrokeWidth,
                StrokeLineCap = props.TryGetValue("stroke-linecap", out var lc) ? lc : parentStyle.StrokeLineCap,
                StrokeLineJoin = props.TryGetValue("stroke-linejoin", out var lj) ? lj : parentStyle.StrokeLineJoin,
                StrokeMiterLimit = props.TryGetValue("stroke-miterlimit", out var ml) ? ParseDouble(ml, parentStyle.StrokeMiterLimit) : parentStyle.StrokeMiterLimit,
                FillRule = props.TryGetValue("fill-rule", out var fr) ? fr : parentStyle.FillRule,
                FillOpacity = props.TryGetValue("fill-opacity", out var fo) ? ParseDouble(fo, 1.0) : parentStyle.FillOpacity,
                StrokeOpacity = props.TryGetValue("stroke-opacity", out var so) ? ParseDouble(so, 1.0) : parentStyle.StrokeOpacity,
                Opacity = parentStyle.Opacity * (props.TryGetValue("opacity", out var op) ? ParseDouble(op, 1.0) : 1.0),
                Transform = combinedTransform
            };

            // Resolve clip-path and mask on this element (in combinedTransform space)
            var nextGroupClips = activeGroupClips;
            var localClips = new List<ParsedClipEntry>();

            void CollectClipRef(string? attrVal, Dictionary<string, List<ParsedClipShape>> table, bool isGroup)
            {
                if (string.IsNullOrWhiteSpace(attrVal))
                {
                    return;
                }

                var m = UrlRefRegex.Match(attrVal);
                if (!m.Success)
                {
                    return;
                }

                var id = m.Groups[1].Value;
                if (!table.TryGetValue(id, out var shapes) || shapes.Count == 0)
                {
                    return;
                }

                // Skip trivial canvas-sized rect clip when no transform is applied
                if (shapes.Count == 1 && shapes[0].IsCanvasRect(viewBox) && combinedTransform.IsIdentity)
                {
                    return;
                }

                var targetList = isGroup
                    ? (nextGroupClips = new List<ParsedClipEntry>(nextGroupClips))
                    : localClips;

                foreach (var shape in shapes)
                {
                    if (isGroup)
                    {
                        // Group clip applies in the group's coordinate space (combinedTransform)
                        var clipMatrix = shape.Transform.IsIdentity
                            ? combinedTransform
                            : combinedTransform.IsIdentity
                                ? shape.Transform
                                : shape.Transform * combinedTransform;
                        targetList.Add(new ParsedClipEntry(shape.PathData, clipMatrix));
                    }
                    else
                    {
                        // Element-level clip/mask applies in element's local space (after element Transform is pushed)
                        targetList.Add(new ParsedClipEntry(shape.PathData, shape.Transform));
                    }
                }
            }

            if (tag == "g")
            {
                if (props.TryGetValue("clip-path", out var cpRef))
                {
                    CollectClipRef(cpRef, clipDefs, isGroup: true);
                }
                if (props.TryGetValue("mask", out var maskRef))
                {
                    CollectClipRef(maskRef, maskDefs, isGroup: true);
                }

                WalkElements(el, style, nextGroupClips, viewBox, cssRules, gradients, clipDefs, maskDefs, layers, debugName);
                continue;
            }

            if (props.TryGetValue("clip-path", out var elemCp))
            {
                CollectClipRef(elemCp, clipDefs, isGroup: false);
            }
            if (props.TryGetValue("mask", out var elemMask))
            {
                CollectClipRef(elemMask, maskDefs, isGroup: false);
            }

            var fillPaint = ResolvePaint(style.Fill, style.FillOpacity, gradients, debugName);
            var strokePaint = ResolvePaint(style.Stroke, style.StrokeOpacity, gradients, debugName);

            if (props.TryGetValue("mix-blend-mode", out var blendMode))
            {
                fillPaint = AdaptPaintForBlendMode(fillPaint, blendMode);
                strokePaint = AdaptPaintForBlendMode(strokePaint, blendMode);
            }

            if (fillPaint is null && strokePaint is null && tag != "text")
            {
                continue;
            }

            var layer = BuildShapeLayer(tag, el, style, fillPaint, strokePaint, activeGroupClips, localClips, debugName);
            if (layer is not null)
            {
                layers.Add(layer);
            }
        }
    }

    private static ParsedLayer? BuildShapeLayer(
        string tag,
        XElement el,
        InheritedStyle style,
        ParsedPaint? fillPaint,
        ParsedPaint? strokePaint,
        List<ParsedClipEntry> groupClips,
        List<ParsedClipEntry> localClips,
        string debugName)
    {
        var lineCap = ParseLineCap(style.StrokeLineCap);
        var lineJoin = ParseLineJoin(style.StrokeLineJoin);
        var groupClipArr = groupClips.Count > 0 ? groupClips.ToArray() : null;
        var localClipArr = localClips.Count > 0 ? localClips.ToArray() : null;
        Matrix? transform = style.Transform.IsIdentity ? null : style.Transform;

        switch (tag)
        {
            case "path":
            {
                var d = el.Attribute("d")?.Value;
                if (string.IsNullOrWhiteSpace(d))
                {
                    return null;
                }

                var isEvenOdd = string.Equals(style.FillRule, "evenodd", StringComparison.OrdinalIgnoreCase);
                var data = (isEvenOdd ? "F0 " : "F1 ") + NormalizePathData(d);
                return new ParsedLayer
                {
                    Kind = LayerShapeKind.Path,
                    PathData = data,
                    Fill = fillPaint,
                    Stroke = strokePaint,
                    StrokeWidth = style.StrokeWidth,
                    StrokeLineCap = lineCap,
                    StrokeLineJoin = lineJoin,
                    StrokeMiterLimit = style.StrokeMiterLimit,
                    Opacity = style.Opacity,
                    Transform = transform,
                    GroupClips = groupClipArr,
                    LocalClips = localClipArr
                };
            }
            case "rect":
            {
                var x = ParseDouble(el.Attribute("x")?.Value, 0);
                var y = ParseDouble(el.Attribute("y")?.Value, 0);
                var w = ParseDouble(el.Attribute("width")?.Value, 0);
                var h = ParseDouble(el.Attribute("height")?.Value, 0);
                if (w <= 0 || h <= 0)
                {
                    return null;
                }

                var hasRx = el.Attribute("rx") is not null;
                var hasRy = el.Attribute("ry") is not null;
                var rx = hasRx ? ParseDouble(el.Attribute("rx")!.Value, 0) : 0;
                var ry = hasRy ? ParseDouble(el.Attribute("ry")!.Value, 0) : 0;
                if (hasRx && !hasRy) ry = rx;
                else if (hasRy && !hasRx) rx = ry;
                rx = Math.Clamp(rx, 0, w * 0.5);
                ry = Math.Clamp(ry, 0, h * 0.5);

                return new ParsedLayer
                {
                    Kind = LayerShapeKind.Rect,
                    RectBounds = new Rect(x, y, w, h),
                    RadiusX = rx,
                    RadiusY = ry,
                    Fill = fillPaint,
                    Stroke = strokePaint,
                    StrokeWidth = style.StrokeWidth,
                    StrokeLineCap = lineCap,
                    StrokeLineJoin = lineJoin,
                    StrokeMiterLimit = style.StrokeMiterLimit,
                    Opacity = style.Opacity,
                    Transform = transform,
                    GroupClips = groupClipArr,
                    LocalClips = localClipArr
                };
            }
            case "circle":
            {
                var cx = ParseDouble(el.Attribute("cx")?.Value, 0);
                var cy = ParseDouble(el.Attribute("cy")?.Value, 0);
                var r = ParseDouble(el.Attribute("r")?.Value, 0);
                if (r <= 0)
                {
                    return null;
                }

                return new ParsedLayer
                {
                    Kind = LayerShapeKind.Ellipse,
                    Center = new Point(cx, cy),
                    RadiusX = r,
                    RadiusY = r,
                    Fill = fillPaint,
                    Stroke = strokePaint,
                    StrokeWidth = style.StrokeWidth,
                    StrokeLineCap = lineCap,
                    StrokeLineJoin = lineJoin,
                    StrokeMiterLimit = style.StrokeMiterLimit,
                    Opacity = style.Opacity,
                    Transform = transform,
                    GroupClips = groupClipArr,
                    LocalClips = localClipArr
                };
            }
            case "ellipse":
            {
                var cx = ParseDouble(el.Attribute("cx")?.Value, 0);
                var cy = ParseDouble(el.Attribute("cy")?.Value, 0);
                var rx = ParseDouble(el.Attribute("rx")?.Value, 0);
                var ry = ParseDouble(el.Attribute("ry")?.Value, 0);
                if (rx <= 0 || ry <= 0)
                {
                    return null;
                }

                return new ParsedLayer
                {
                    Kind = LayerShapeKind.Ellipse,
                    Center = new Point(cx, cy),
                    RadiusX = rx,
                    RadiusY = ry,
                    Fill = fillPaint,
                    Stroke = strokePaint,
                    StrokeWidth = style.StrokeWidth,
                    StrokeLineCap = lineCap,
                    StrokeLineJoin = lineJoin,
                    StrokeMiterLimit = style.StrokeMiterLimit,
                    Opacity = style.Opacity,
                    Transform = transform,
                    GroupClips = groupClipArr,
                    LocalClips = localClipArr
                };
            }
            case "line":
            {
                var x1 = ParseDouble(el.Attribute("x1")?.Value, 0);
                var y1 = ParseDouble(el.Attribute("y1")?.Value, 0);
                var x2 = ParseDouble(el.Attribute("x2")?.Value, 0);
                var y2 = ParseDouble(el.Attribute("y2")?.Value, 0);
                return new ParsedLayer
                {
                    Kind = LayerShapeKind.Polygon,
                    Points = [new Point(x1, y1), new Point(x2, y2)],
                    IsPolygonClosed = false,
                    Fill = null,
                    Stroke = strokePaint,
                    StrokeWidth = style.StrokeWidth,
                    StrokeLineCap = lineCap,
                    StrokeLineJoin = lineJoin,
                    StrokeMiterLimit = style.StrokeMiterLimit,
                    Opacity = style.Opacity,
                    Transform = transform,
                    GroupClips = groupClipArr,
                    LocalClips = localClipArr
                };
            }
            case "polygon":
            case "polyline":
            {
                var pts = ParsePoints(el.Attribute("points")?.Value);
                if (pts.Length < 2)
                {
                    return null;
                }

                return new ParsedLayer
                {
                    Kind = LayerShapeKind.Polygon,
                    Points = pts,
                    IsPolygonClosed = tag == "polygon",
                    Fill = tag == "polygon" ? fillPaint : fillPaint,
                    Stroke = strokePaint,
                    StrokeWidth = style.StrokeWidth,
                    StrokeLineCap = lineCap,
                    StrokeLineJoin = lineJoin,
                    StrokeMiterLimit = style.StrokeMiterLimit,
                    Opacity = style.Opacity,
                    Transform = transform,
                    GroupClips = groupClipArr,
                    LocalClips = localClipArr
                };
            }
            case "text":
            {
                var txt = el.Value.Trim();
                if (string.IsNullOrEmpty(txt))
                {
                    return null;
                }

                return new ParsedLayer
                {
                    Kind = LayerShapeKind.Text,
                    Text = txt,
                    FontFamilyName = el.Attribute("font-family")?.Value,
                    TextX = ParseDouble(el.Attribute("x")?.Value, 0),
                    TextY = ParseDouble(el.Attribute("y")?.Value, 0),
                    FontSize = ParseDouble(el.Attribute("font-size")?.Value, 8),
                    TextBold = string.Equals(el.Attribute("font-weight")?.Value, "bold", StringComparison.OrdinalIgnoreCase),
                    TextAnchor = el.Attribute("text-anchor")?.Value,
                    Fill = fillPaint,
                    Opacity = style.Opacity,
                    Transform = transform,
                    GroupClips = groupClipArr,
                    LocalClips = localClipArr
                };
            }
            default:
                throw new InvalidDataException($"{debugName}: unsupported SVG element <{tag}>.");
        }
    }

    private static List<ParsedClipShape> ParseClipShapes(XElement container, Dictionary<string, Dictionary<string, string>> cssRules)
    {
        var list = new List<ParsedClipShape>();
        foreach (var child in container.Elements())
        {
            var tag = child.Name.LocalName;
            var props = CollectElementProperties(child, cssRules);
            var tf = props.TryGetValue("transform", out var tfStr) ? ParseTransform(tfStr) : Matrix.Identity;

            switch (tag)
            {
                case "rect":
                {
                    var x = ParseDouble(child.Attribute("x")?.Value, 0);
                    var y = ParseDouble(child.Attribute("y")?.Value, 0);
                    var w = ParseDouble(child.Attribute("width")?.Value, 0);
                    var h = ParseDouble(child.Attribute("height")?.Value, 0);
                    var rx = ParseDouble(child.Attribute("rx")?.Value, 0);
                    var ry = child.Attribute("ry") is not null ? ParseDouble(child.Attribute("ry")!.Value, 0) : rx;
                    var path = BuildRectPathData(x, y, w, h, rx, ry);
                    list.Add(new ParsedClipShape(path, tf, rx == 0 && ry == 0 ? new Rect(x, y, w, h) : null));
                    break;
                }
                case "path":
                {
                    var d = child.Attribute("d")?.Value;
                    if (!string.IsNullOrWhiteSpace(d))
                    {
                        var evenOdd = string.Equals(props.GetValueOrDefault("fill-rule"), "evenodd", StringComparison.OrdinalIgnoreCase) ||
                                      string.Equals(props.GetValueOrDefault("clip-rule"), "evenodd", StringComparison.OrdinalIgnoreCase);
                        list.Add(new ParsedClipShape((evenOdd ? "F0 " : "F1 ") + NormalizePathData(d), tf, null));
                    }
                    break;
                }
                case "circle":
                {
                    var cx = ParseDouble(child.Attribute("cx")?.Value, 0);
                    var cy = ParseDouble(child.Attribute("cy")?.Value, 0);
                    var r = ParseDouble(child.Attribute("r")?.Value, 0);
                    var path = $"F1 M{Fmt(cx - r)},{Fmt(cy)} A{Fmt(r)},{Fmt(r)} 0 1 0 {Fmt(cx + r)},{Fmt(cy)} A{Fmt(r)},{Fmt(r)} 0 1 0 {Fmt(cx - r)},{Fmt(cy)} Z";
                    list.Add(new ParsedClipShape(path, tf, null));
                    break;
                }
                case "ellipse":
                {
                    var cx = ParseDouble(child.Attribute("cx")?.Value, 0);
                    var cy = ParseDouble(child.Attribute("cy")?.Value, 0);
                    var rx = ParseDouble(child.Attribute("rx")?.Value, 0);
                    var ry = ParseDouble(child.Attribute("ry")?.Value, 0);
                    var path = $"F1 M{Fmt(cx - rx)},{Fmt(cy)} A{Fmt(rx)},{Fmt(ry)} 0 1 0 {Fmt(cx + rx)},{Fmt(cy)} A{Fmt(rx)},{Fmt(ry)} 0 1 0 {Fmt(cx - rx)},{Fmt(cy)} Z";
                    list.Add(new ParsedClipShape(path, tf, null));
                    break;
                }
                case "polygon":
                {
                    var pts = ParsePoints(child.Attribute("points")?.Value);
                    if (pts.Length >= 3)
                    {
                        var sb = new StringBuilder("F1 M");
                        sb.Append($"{Fmt(pts[0].X)},{Fmt(pts[0].Y)}");
                        for (var i = 1; i < pts.Length; i++)
                        {
                            sb.Append($" L{Fmt(pts[i].X)},{Fmt(pts[i].Y)}");
                        }
                        sb.Append(" Z");
                        list.Add(new ParsedClipShape(sb.ToString(), tf, null));
                    }
                    break;
                }
            }
        }
        return list;
    }

    private static string BuildRectPathData(double x, double y, double w, double h, double rx, double ry)
    {
        rx = Math.Clamp(rx, 0, w * 0.5);
        ry = Math.Clamp(ry, 0, h * 0.5);
        if (rx <= 0 && ry <= 0)
        {
            return $"F1 M{Fmt(x)},{Fmt(y)} H{Fmt(x + w)} V{Fmt(y + h)} H{Fmt(x)} Z";
        }
        return $"F1 M{Fmt(x + rx)},{Fmt(y)} H{Fmt(x + w - rx)} A{Fmt(rx)},{Fmt(ry)} 0 0 1 {Fmt(x + w)},{Fmt(y + ry)} V{Fmt(y + h - ry)} A{Fmt(rx)},{Fmt(ry)} 0 0 1 {Fmt(x + w - rx)},{Fmt(y + h)} H{Fmt(x + rx)} A{Fmt(rx)},{Fmt(ry)} 0 0 1 {Fmt(x)},{Fmt(y + h - ry)} V{Fmt(y + ry)} A{Fmt(rx)},{Fmt(ry)} 0 0 1 {Fmt(x + rx)},{Fmt(y)} Z";
    }

    private static ParsedGradient ParseLinearGradient(XElement el)
    {
        var userSpace = string.Equals(el.Attribute("gradientUnits")?.Value, "userSpaceOnUse", StringComparison.OrdinalIgnoreCase);
        var x1 = ParseGradientCoord(el.Attribute("x1")?.Value, 0.0, userSpace);
        var y1 = ParseGradientCoord(el.Attribute("y1")?.Value, 0.0, userSpace);
        var x2 = ParseGradientCoord(el.Attribute("x2")?.Value, userSpace ? 0.0 : 1.0, userSpace);
        var y2 = ParseGradientCoord(el.Attribute("y2")?.Value, 0.0, userSpace);
        var tf = el.Attribute("gradientTransform")?.Value is { Length: > 0 } gt ? ParseTransform(gt) : Matrix.Identity;
        var stops = ParseGradientStops(el);
        return new ParsedGradient(false, x1, y1, x2, y2, 0, 0, 0, 0, 0, userSpace, tf, stops);
    }

    private static ParsedGradient ParseRadialGradient(XElement el)
    {
        var userSpace = string.Equals(el.Attribute("gradientUnits")?.Value, "userSpaceOnUse", StringComparison.OrdinalIgnoreCase);
        var cx = ParseGradientCoord(el.Attribute("cx")?.Value, userSpace ? 0.0 : 0.5, userSpace);
        var cy = ParseGradientCoord(el.Attribute("cy")?.Value, userSpace ? 0.0 : 0.5, userSpace);
        var r = ParseGradientCoord(el.Attribute("r")?.Value, userSpace ? 0.0 : 0.5, userSpace);
        var fx = el.Attribute("fx") is not null ? ParseGradientCoord(el.Attribute("fx")!.Value, cx, userSpace) : cx;
        var fy = el.Attribute("fy") is not null ? ParseGradientCoord(el.Attribute("fy")!.Value, cy, userSpace) : cy;
        var tf = el.Attribute("gradientTransform")?.Value is { Length: > 0 } gt ? ParseTransform(gt) : Matrix.Identity;
        var stops = ParseGradientStops(el);
        return new ParsedGradient(true, 0, 0, 0, 0, cx, cy, r, fx, fy, userSpace, tf, stops);
    }

    private static List<ParsedStop> ParseGradientStops(XElement el)
    {
        var stopEls = el.Elements().Where(c => c.Name.LocalName == "stop").ToList();
        var stops = new List<ParsedStop>(stopEls.Count);
        for (var i = 0; i < stopEls.Count; i++)
        {
            var s = stopEls[i];
            var styleMap = ParseInlineStyle(s.Attribute("style")?.Value);
            var offsetRaw = s.Attribute("offset")?.Value ?? styleMap.GetValueOrDefault("offset");
            double offset;
            if (string.IsNullOrWhiteSpace(offsetRaw))
            {
                offset = stopEls.Count <= 1 ? 0.0 : (double)i / (stopEls.Count - 1);
            }
            else if (offsetRaw.EndsWith('%'))
            {
                offset = ParseDouble(offsetRaw[..^1], 0.0) / 100.0;
            }
            else
            {
                offset = ParseDouble(offsetRaw, 0.0);
            }

            var colorRaw = s.Attribute("stop-color")?.Value ?? styleMap.GetValueOrDefault("stop-color") ?? "#000000";
            var opacityRaw = s.Attribute("stop-opacity")?.Value ?? styleMap.GetValueOrDefault("stop-opacity");
            var opacity = ParseDouble(opacityRaw, 1.0);
            var argb = ParseColorToArgb(colorRaw, opacity);
            stops.Add(new ParsedStop(Math.Clamp(offset, 0.0, 1.0), argb));
        }
        return stops;
    }

    private static double ParseGradientCoord(string? raw, double defaultVal, bool userSpace)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return defaultVal;
        }
        raw = raw.Trim();
        if (raw.EndsWith('%'))
        {
            var pct = ParseDouble(raw[..^1], 0.0) / 100.0;
            return pct;
        }
        return ParseDouble(raw, defaultVal);
    }

    private static ParsedPaint? ResolvePaint(
        string? raw,
        double opacity,
        Dictionary<string, ParsedGradient> gradients,
        string debugName)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        raw = raw.Trim();
        if (raw.Equals("none", StringComparison.OrdinalIgnoreCase) ||
            raw.Equals("transparent", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var urlMatch = UrlRefRegex.Match(raw);
        if (urlMatch.Success)
        {
            var id = urlMatch.Groups[1].Value;
            if (!gradients.TryGetValue(id, out var grad))
            {
                throw new InvalidDataException($"{debugName}: paint references unknown gradient '#{id}'.");
            }

            return new ParsedPaint(null, grad);
        }

        var argb = ParseColorToArgb(raw, opacity);
        return new ParsedPaint(argb, null);
    }

    private static ParsedPaint? AdaptPaintForBlendMode(ParsedPaint? paint, string blendMode)
    {
        if (paint is null) return null;
        var mode = blendMode.Trim().ToLowerInvariant();
        if (mode is not ("multiply" or "screen")) return paint;

        uint MapColor(uint argb)
        {
            var a = (argb >> 24) & 0xFF;
            var r = (argb >> 16) & 0xFF;
            var g = (argb >> 8) & 0xFF;
            var b = argb & 0xFF;
            if (mode == "multiply")
            {
                // White (#FFFFFF) is fully transparent under multiply; darker hues darken proportionally
                var maxC = Math.Max(r, Math.Max(g, b));
                var minC = Math.Min(r, Math.Min(g, b));
                var alphaFactor = 1.0 - (0.299 * r + 0.587 * g + 0.114 * b) / 255.0;
                // Slightly darken RGB to compensate for SrcOver vs Multiply
                var na = (byte)Math.Clamp(Math.Round(a * Math.Min(1.0, alphaFactor * 1.15)), 0, 255);
                var nr = (byte)Math.Clamp(Math.Round(r * 0.65), 0, 255);
                var ng = (byte)Math.Clamp(Math.Round(g * 0.65), 0, 255);
                var nb = (byte)Math.Clamp(Math.Round(b * 0.75), 0, 255);
                if (minC >= 250 && maxC >= 250) na = 0;
                return ((uint)na << 24) | ((uint)nr << 16) | ((uint)ng << 8) | nb;
            }
            else
            {
                // Black (#000000) is fully transparent under screen; bright pixels lighten
                var maxC = Math.Max(r, Math.Max(g, b));
                var na = (byte)Math.Clamp(Math.Round(a * (maxC / 255.0) * 0.75), 0, 255);
                return ((uint)na << 24) | (r << 16) | (g << 8) | b;
            }
        }

        if (paint.SolidArgb.HasValue)
        {
            return new ParsedPaint(MapColor(paint.SolidArgb.Value), null);
        }

        var g = paint.Gradient!;
        var mappedStops = g.Stops.Select(s => new ParsedStop(s.Offset, MapColor(s.Argb))).ToList();
        return new ParsedPaint(null, g with { Stops = mappedStops });
    }

    private static uint ParseColorToArgb(string raw, double opacity)
    {
        raw = raw.Trim();
        if (raw.Equals("currentColor", StringComparison.OrdinalIgnoreCase))
        {
            raw = "#6C707E";
        }

        Color color;
        if (raw.StartsWith('#'))
        {
            var hex = raw[1..];
            if (hex.Length == 3)
            {
                var r = Convert.ToByte(new string(hex[0], 2), 16);
                var g = Convert.ToByte(new string(hex[1], 2), 16);
                var b = Convert.ToByte(new string(hex[2], 2), 16);
                color = Color.FromArgb(255, r, g, b);
            }
            else if (hex.Length == 4)
            {
                var r = Convert.ToByte(new string(hex[0], 2), 16);
                var g = Convert.ToByte(new string(hex[1], 2), 16);
                var b = Convert.ToByte(new string(hex[2], 2), 16);
                var a = Convert.ToByte(new string(hex[3], 2), 16);
                color = Color.FromArgb(a, r, g, b);
            }
            else if (hex.Length == 6)
            {
                var r = Convert.ToByte(hex[0..2], 16);
                var g = Convert.ToByte(hex[2..4], 16);
                var b = Convert.ToByte(hex[4..6], 16);
                color = Color.FromArgb(255, r, g, b);
            }
            else if (hex.Length == 8)
            {
                // SVG #RRGGBBAA (unlike XAML #AARRGGBB!)
                var r = Convert.ToByte(hex[0..2], 16);
                var g = Convert.ToByte(hex[2..4], 16);
                var b = Convert.ToByte(hex[4..6], 16);
                var a = Convert.ToByte(hex[6..8], 16);
                color = Color.FromArgb(a, r, g, b);
            }
            else
            {
                throw new InvalidDataException($"Unsupported hex color: {raw}");
            }
        }
        else if (raw.StartsWith("rgb", StringComparison.OrdinalIgnoreCase))
        {
            var nums = NumberRegex.Matches(raw).Select(m => double.Parse(m.Value, CultureInfo.InvariantCulture)).ToArray();
            var r = (byte)Math.Clamp(Math.Round(nums[0]), 0, 255);
            var g = (byte)Math.Clamp(Math.Round(nums[1]), 0, 255);
            var b = (byte)Math.Clamp(Math.Round(nums[2]), 0, 255);
            var a = nums.Length >= 4 ? (byte)Math.Clamp(Math.Round(nums[3] * 255.0), 0, 255) : (byte)255;
            color = Color.FromArgb(a, r, g, b);
        }
        else
        {
            color = Color.Parse(raw);
        }

        if (opacity < 1.0)
        {
            var finalA = (byte)Math.Clamp(Math.Round(color.A * opacity), 0, 255);
            color = Color.FromArgb(finalA, color.R, color.G, color.B);
        }

        return color.ToUInt32();
    }

    private static void ParseStyleBlock(string css, Dictionary<string, Dictionary<string, string>> cssRules)
    {
        foreach (Match match in CssRuleRegex.Matches(css))
        {
            var selectors = match.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var decls = ParseInlineStyle(match.Groups[2].Value);
            foreach (var sel in selectors)
            {
                if (!sel.StartsWith('.'))
                {
                    continue;
                }

                var cls = sel[1..].Trim();
                if (!cssRules.TryGetValue(cls, out var existing))
                {
                    existing = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    cssRules[cls] = existing;
                }
                foreach (var kv in decls)
                {
                    existing[kv.Key] = kv.Value;
                }
            }
        }
    }

    private static Dictionary<string, string> ParseInlineStyle(string? style)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(style))
        {
            return map;
        }
        foreach (var part in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var idx = part.IndexOf(':');
            if (idx <= 0) continue;
            var k = part[..idx].Trim();
            var v = part[(idx + 1)..].Trim();
            if (k.Length > 0 && v.Length > 0)
            {
                map[k] = v;
            }
        }
        return map;
    }

    private static Dictionary<string, string> CollectElementProperties(
        XElement el,
        Dictionary<string, Dictionary<string, string>> cssRules)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // 1. XML presentation attributes (lowest priority compared to CSS class / inline style)
        foreach (var attr in el.Attributes())
        {
            var name = attr.Name.LocalName;
            if (name is "style" or "class") continue;
            map[name] = attr.Value;
        }

        // 2. CSS class rules (higher than presentation attributes)
        if (el.Attribute("class")?.Value is { Length: > 0 } classList)
        {
            foreach (var cls in classList.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (cssRules.TryGetValue(cls, out var rules))
                {
                    foreach (var kv in rules)
                    {
                        map[kv.Key] = kv.Value;
                    }
                }
            }
        }

        // 3. Inline style="" (highest priority)
        if (el.Attribute("style")?.Value is { Length: > 0 } inlineStyle)
        {
            foreach (var kv in ParseInlineStyle(inlineStyle))
            {
                map[kv.Key] = kv.Value;
            }
        }

        return map;
    }

    private static Matrix ParseTransform(string raw)
    {
        var result = Matrix.Identity;
        // SVG transform="T1 T2" applies T2 first then T1: p' = T1(T2(p))
        // In Avalonia row-vector math: p * (M2 * M1)
        var ops = new List<Matrix>();
        foreach (Match match in TransformFuncRegex.Matches(raw))
        {
            var name = match.Groups[1].Value.ToLowerInvariant();
            var args = NumberRegex.Matches(match.Groups[2].Value)
                                  .Select(m => double.Parse(m.Value, CultureInfo.InvariantCulture))
                                  .ToArray();
            Matrix m = name switch
            {
                "matrix" when args.Length >= 6 => new Matrix(args[0], args[1], args[2], args[3], args[4], args[5]),
                "translate" when args.Length >= 1 => Matrix.CreateTranslation(args[0], args.Length >= 2 ? args[1] : 0),
                "scale" when args.Length >= 1 => Matrix.CreateScale(args[0], args.Length >= 2 ? args[1] : args[0]),
                "rotate" when args.Length >= 3 =>
                    Matrix.CreateTranslation(-args[1], -args[2]) *
                    Matrix.CreateRotation(args[0] * Math.PI / 180.0) *
                    Matrix.CreateTranslation(args[1], args[2]),
                "rotate" when args.Length >= 1 => Matrix.CreateRotation(args[0] * Math.PI / 180.0),
                "skewx" when args.Length >= 1 => Matrix.CreateSkew(args[0] * Math.PI / 180.0, 0),
                "skewy" when args.Length >= 1 => Matrix.CreateSkew(0, args[0] * Math.PI / 180.0),
                _ => throw new InvalidDataException($"Unsupported SVG transform: {match.Value}")
            };
            ops.Add(m);
        }

        for (var i = ops.Count - 1; i >= 0; i--)
        {
            result = result.IsIdentity ? ops[i] : result * ops[i];
        }

        return result;
    }

    private static Rect ParseViewBox(string? viewBoxStr, double? width, double? height, string debugName)
    {
        if (!string.IsNullOrWhiteSpace(viewBoxStr))
        {
            var nums = NumberRegex.Matches(viewBoxStr)
                                  .Select(m => double.Parse(m.Value, CultureInfo.InvariantCulture))
                                  .ToArray();
            if (nums.Length == 4 && nums[2] > 0 && nums[3] > 0)
            {
                return new Rect(nums[0], nums[1], nums[2], nums[3]);
            }
        }

        if (width is > 0 && height is > 0)
        {
            return new Rect(0, 0, width.Value, height.Value);
        }

        throw new InvalidDataException($"{debugName}: missing valid viewBox and width/height.");
    }

    private static double? ParseLength(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var m = NumberRegex.Match(raw);
        return m.Success ? double.Parse(m.Value, CultureInfo.InvariantCulture) : null;
    }

    private static double ParseDouble(string? raw, double fallback)
    {
        if (string.IsNullOrWhiteSpace(raw)) return fallback;
        var m = NumberRegex.Match(raw);
        return m.Success ? double.Parse(m.Value, CultureInfo.InvariantCulture) : fallback;
    }

    private static Point[] ParsePoints(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return [];
        var nums = NumberRegex.Matches(raw).Select(m => double.Parse(m.Value, CultureInfo.InvariantCulture)).ToArray();
        var count = nums.Length / 2;
        var pts = new Point[count];
        for (var i = 0; i < count; i++)
        {
            pts[i] = new Point(nums[i * 2], nums[i * 2 + 1]);
        }
        return pts;
    }

    private static PenLineCap ParseLineCap(string raw) => raw.Trim().ToLowerInvariant() switch
    {
        "round" => PenLineCap.Round,
        "square" => PenLineCap.Square,
        _ => PenLineCap.Flat
    };

    private static PenLineJoin ParseLineJoin(string raw) => raw.Trim().ToLowerInvariant() switch
    {
        "round" => PenLineJoin.Round,
        "bevel" => PenLineJoin.Bevel,
        _ => PenLineJoin.Miter
    };

    private static string NormalizePathData(string d)
    {
        return Regex.Replace(d.Trim(), @"\s+", " ");
    }

    private static bool IsSingleNeutralColor(ParsedSvgDoc doc)
    {
        uint? singleColor = null;
        foreach (var layer in doc.Layers)
        {
            if (layer.Fill is not null)
            {
                if (layer.Fill.Gradient is not null) return false;
                var c = layer.Fill.SolidArgb!.Value & 0x00FFFFFFu;
                if (singleColor is null) singleColor = c;
                else if (singleColor != c) return false;
            }
            if (layer.Stroke is not null)
            {
                if (layer.Stroke.Gradient is not null) return false;
                var c = layer.Stroke.SolidArgb!.Value & 0x00FFFFFFu;
                if (singleColor is null) singleColor = c;
                else if (singleColor != c) return false;
            }
        }
        if (singleColor is null) return false;
        // Neutral JetBrains grey / slate icon tones (R≈G≈B within small cool tint delta <= 25)
        var r = (int)((singleColor.Value >> 16) & 0xFF);
        var g = (int)((singleColor.Value >> 8) & 0xFF);
        var b = (int)(singleColor.Value & 0xFF);
        var spread = Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b));
        return spread <= 28;
    }

    private static Rect ComputeVisualBounds(ParsedSvgDoc doc)
    {
        Rect? union = null;
        foreach (var layer in doc.Layers)
        {
            Geometry? geo = layer.Kind switch
            {
                LayerShapeKind.Path when !string.IsNullOrEmpty(layer.PathData) => StreamGeometry.Parse(layer.PathData),
                LayerShapeKind.Rect when layer.RectBounds.HasValue => new RectangleGeometry(layer.RectBounds.Value, layer.RadiusX, layer.RadiusY),
                LayerShapeKind.Ellipse when layer.Center.HasValue => new EllipseGeometry { Center = layer.Center.Value, RadiusX = layer.RadiusX, RadiusY = layer.RadiusY },
                LayerShapeKind.Polygon when layer.Points is { Length: > 0 } => new PolylineGeometry(layer.Points, layer.IsPolygonClosed),
                _ => null
            };
            if (geo is null) continue;
            if (layer.Transform.HasValue && !layer.Transform.Value.IsIdentity)
            {
                geo.Transform = new MatrixTransform(layer.Transform.Value);
            }

            var b = geo.Bounds;
            if (layer.Stroke is not null && layer.StrokeWidth > 0)
            {
                var pad = layer.StrokeWidth * 0.5;
                b = b.Inflate(pad);
            }

            // Clamp to original SVG viewBox (matching SVG overflow:hidden)
            b = b.Intersect(doc.ViewBox);
            if (b.Width > 0 || b.Height > 0)
            {
                union = union.HasValue ? union.Value.Union(b) : b;
            }
        }
        return union ?? doc.ViewBox;
    }

    private static Rect ComputeCenteredViewBox(Rect rawViewBox, Rect visualBounds)
    {
        if (rawViewBox.Width <= 0 || rawViewBox.Height <= 0 || visualBounds.Width <= 0 || visualBounds.Height <= 0)
        {
            return rawViewBox;
        }

        var vcx = rawViewBox.X + rawViewBox.Width * 0.5;
        var vcy = rawViewBox.Y + rawViewBox.Height * 0.5;
        var gcx = visualBounds.X + visualBounds.Width * 0.5;
        var gcy = visualBounds.Y + visualBounds.Height * 0.5;

        var shiftX = vcx - gcx;
        var shiftY = vcy - gcy;

        // Only recenter icons with genuine structural off-center displacement (>= 9% of ViewBox, e.g. >= 1.44px on 16x16),
        // preserving subtle <= 1px optical balancing designed for asymmetric arrows/play glyphs.
        var relX = Math.Abs(shiftX) / rawViewBox.Width;
        var relY = Math.Abs(shiftY) / rawViewBox.Height;
        if (relX < 0.09 && relY < 0.09)
        {
            return rawViewBox;
        }

        // Snap shift to whole pixels on standard icon grids (<= 32px) so .0 and .5 stroke alignments remain razor-sharp
        double applyX = relX >= 0.06 ? (rawViewBox.Width <= 32 ? Math.Round(shiftX) : shiftX) : 0;
        double applyY = relY >= 0.06 ? (rawViewBox.Height <= 32 ? Math.Round(shiftY) : shiftY) : 0;
        if (Math.Abs(applyX) < 1e-6 && Math.Abs(applyY) < 1e-6)
        {
            return rawViewBox;
        }

        // Shifting ViewBox origin by (-applyX, -applyY) translates rendered artwork by (+applyX, +applyY) with zero scaling distortion
        return new Rect(rawViewBox.X - applyX, rawViewBox.Y - applyY, rawViewBox.Width, rawViewBox.Height);
    }

    #endregion

    #region C# Code Emission

    private static async Task EmitIconKindEnumAsync(string generatedIconsDir, List<ParsedIconEntry> icons)
    {
        var sb = new StringBuilder();
        sb.AppendLine("// This code is auto generated. Do not modify.");
        sb.AppendLine($"namespace {PackageNamespace};");
        sb.AppendLine();
        sb.AppendLine($"public enum {PackageName}IconKind");
        sb.AppendLine("{");
        for (var i = 0; i < icons.Count; i++)
        {
            sb.AppendLine($"    {icons[i].Id} = {i + 1},");
        }
        sb.AppendLine("}");
        await File.WriteAllTextAsync(Path.Combine(generatedIconsDir, $"{PackageName}IconKind.g.cs"), sb.ToString(), Encoding.UTF8);
    }

    private static async Task EmitCategoryIconClassesAsync(string generatedIconsDir, List<ParsedIconEntry> icons)
    {
        foreach (var group in icons.GroupBy(i => i.Category))
        {
            var sb = new StringBuilder(256 * 1024);
            sb.AppendLine("// This code is auto generated. Do not modify.");
            sb.AppendLine("// Upstream: JetBrains IntelliJ Platform New UI (ExpUI) Icons, Apache 2.0 License, Copyright JetBrains s.r.o.");
            sb.AppendLine("#nullable enable");
            sb.AppendLine();
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using AtomUI.Controls;");
            sb.AppendLine("using Avalonia;");
            sb.AppendLine("using Avalonia.Media;");
            sb.AppendLine();
            sb.AppendLine($"namespace {PackageNamespace};");
            sb.AppendLine();

            foreach (var icon in group)
            {
                var themeType = icon.IsMonochrome ? "IconThemeType.Outlined" : "IconThemeType.MultiColor";
                sb.AppendLine($"public sealed class {icon.Id} : IntIcon");
                sb.AppendLine("{");
                sb.AppendLine($"    public {icon.Id}()");
                sb.AppendLine("    {");
                sb.AppendLine($"        IconTheme = {themeType};");
                sb.AppendLine($"        ViewBox = {FormatRect(icon.CenteredLightViewBox)};");
                sb.AppendLine("    }");
                sb.AppendLine();
                sb.AppendLine("    internal override bool HasGeneratedGeometryMetadata => true;");
                sb.AppendLine($"    internal override Rect GeneratedViewBox => {FormatRect(icon.CenteredLightViewBox)};");
                if (!icon.CenteredLightViewBox.Equals(icon.LightSvg.ViewBox))
                {
                    sb.AppendLine($"    internal override Rect? GeneratedRawViewBox => {FormatRect(icon.LightSvg.ViewBox)};");
                }
                if (icon.CenteredDarkViewBox.HasValue)
                {
                    sb.AppendLine($"    internal override Rect? GeneratedDarkViewBox => {FormatRect(icon.CenteredDarkViewBox.Value)};");
                }
                if (icon.DarkSvg is not null && !icon.DarkSvg.ViewBox.Equals(icon.LightSvg.ViewBox))
                {
                    sb.AppendLine($"    internal override Rect? GeneratedDarkRawViewBox => {FormatRect(icon.DarkSvg.ViewBox)};");
                }
                sb.AppendLine($"    internal override Rect GeneratedGeometryBounds => {FormatRect(icon.GeometryBounds)};");
                if (icon.IsMonochrome)
                {
                    sb.AppendLine("    internal override bool IsMonochrome => true;");
                }
                sb.AppendLine();
                sb.AppendLine("    private static readonly IntIconLayer[] StaticLightLayers = [");
                EmitLayers(sb, icon.LightSvg.Layers);
                sb.AppendLine("    ];");

                if (icon.DarkSvg is not null)
                {
                    sb.AppendLine();
                    sb.AppendLine("    private static readonly IntIconLayer[] StaticDarkLayers = [");
                    EmitLayers(sb, icon.DarkSvg.Layers);
                    sb.AppendLine("    ];");
                }

                sb.AppendLine();
                sb.AppendLine("    internal override IReadOnlyList<IntIconLayer> LightLayers => StaticLightLayers;");
                if (icon.DarkSvg is not null)
                {
                    sb.AppendLine("    internal override IReadOnlyList<IntIconLayer>? DarkLayers => StaticDarkLayers;");
                }
                sb.AppendLine("}");
                sb.AppendLine();
            }

            sb.Length -= Environment.NewLine.Length;
            await File.WriteAllTextAsync(Path.Combine(generatedIconsDir, $"{group.Key}Icons.g.cs"), sb.ToString(), Encoding.UTF8);
        }
    }

    private static void EmitLayers(StringBuilder sb, List<ParsedLayer> layers)
    {
        foreach (var layer in layers)
        {
            sb.Append("        new IntIconLayer { ");
            var parts = new List<string>();
            switch (layer.Kind)
            {
                case LayerShapeKind.Path:
                    parts.Add($"PathData = {EscapeString(layer.PathData!)}");
                    break;
                case LayerShapeKind.Rect:
                    parts.Add($"RectBounds = {FormatRect(layer.RectBounds!.Value)}");
                    if (layer.RadiusX > 0) parts.Add($"RadiusX = {Fmt(layer.RadiusX)}");
                    if (layer.RadiusY > 0) parts.Add($"RadiusY = {Fmt(layer.RadiusY)}");
                    break;
                case LayerShapeKind.Ellipse:
                    parts.Add($"Center = new Point({Fmt(layer.Center!.Value.X)}, {Fmt(layer.Center!.Value.Y)})");
                    parts.Add($"RadiusX = {Fmt(layer.RadiusX)}");
                    parts.Add($"RadiusY = {Fmt(layer.RadiusY)}");
                    break;
                case LayerShapeKind.Polygon:
                    parts.Add($"Points = [{string.Join(", ", layer.Points!.Select(p => $"new Point({Fmt(p.X)}, {Fmt(p.Y)})"))}]");
                    if (!layer.IsPolygonClosed) parts.Add("IsPolygonClosed = false");
                    break;
                case LayerShapeKind.Text:
                    parts.Add($"Text = {EscapeString(layer.Text!)}");
                    if (!string.IsNullOrEmpty(layer.FontFamilyName)) parts.Add($"FontFamilyName = {EscapeString(layer.FontFamilyName)}");
                    parts.Add($"TextX = {Fmt(layer.TextX)}");
                    parts.Add($"TextY = {Fmt(layer.TextY)}");
                    parts.Add($"FontSize = {Fmt(layer.FontSize)}");
                    if (layer.TextBold) parts.Add("TextBold = true");
                    if (!string.IsNullOrEmpty(layer.TextAnchor)) parts.Add($"TextAnchor = {EscapeString(layer.TextAnchor)}");
                    break;
            }

            if (layer.Fill is not null)
            {
                parts.Add($"Fill = {FormatPaint(layer.Fill)}");
            }
            if (layer.Stroke is not null)
            {
                parts.Add($"Stroke = {FormatPaint(layer.Stroke)}");
                if (Math.Abs(layer.StrokeWidth - 1.0) > 1e-6) parts.Add($"StrokeWidth = {Fmt(layer.StrokeWidth)}");
                if (layer.StrokeLineCap != PenLineCap.Flat) parts.Add($"StrokeLineCap = PenLineCap.{layer.StrokeLineCap}");
                if (layer.StrokeLineJoin != PenLineJoin.Miter) parts.Add($"StrokeLineJoin = PenLineJoin.{layer.StrokeLineJoin}");
                if (Math.Abs(layer.StrokeMiterLimit - 4.0) > 1e-6) parts.Add($"StrokeMiterLimit = {Fmt(layer.StrokeMiterLimit)}");
            }
            if (Math.Abs(layer.Opacity - 1.0) > 1e-6)
            {
                parts.Add($"Opacity = {Fmt(layer.Opacity)}");
            }
            if (layer.Transform.HasValue && !layer.Transform.Value.IsIdentity)
            {
                parts.Add($"Transform = {FormatMatrix(layer.Transform.Value)}");
            }
            if (layer.GroupClips is { Length: > 0 })
            {
                parts.Add($"GroupClips = [{string.Join(", ", layer.GroupClips.Select(FormatClip))}]");
            }
            if (layer.LocalClips is { Length: > 0 })
            {
                parts.Add($"LocalClips = [{string.Join(", ", layer.LocalClips.Select(FormatClip))}]");
            }

            sb.Append(string.Join(", ", parts));
            sb.AppendLine(" },");
        }
    }

    private static string FormatClip(ParsedClipEntry c)
    {
        return c.Transform.IsIdentity
            ? $"new IntClipDef({EscapeString(c.PathData)})"
            : $"new IntClipDef({EscapeString(c.PathData)}, {FormatMatrix(c.Transform)})";
    }

    private static string FormatPaint(ParsedPaint paint)
    {
        if (paint.SolidArgb.HasValue)
        {
            return $"new IntSolidPaint(0x{paint.SolidArgb.Value:X8}u)";
        }

        var g = paint.Gradient!;
        var stops = string.Join(", ", g.Stops.Select(s => $"new IntGradientStop({Fmt(s.Offset)}, 0x{s.Argb:X8}u)"));
        var tf = g.Transform.IsIdentity ? "null" : FormatMatrix(g.Transform);
        var us = g.UserSpaceOnUse ? "true" : "false";
        if (!g.IsRadial)
        {
            return $"new IntLinearGradientPaint({Fmt(g.X1)}, {Fmt(g.Y1)}, {Fmt(g.X2)}, {Fmt(g.Y2)}, {us}, {tf}, [{stops}])";
        }

        return $"new IntRadialGradientPaint({Fmt(g.Cx)}, {Fmt(g.Cy)}, {Fmt(g.R)}, {Fmt(g.Fx)}, {Fmt(g.Fy)}, {us}, {tf}, [{stops}])";
    }

    private static async Task EmitIconProviderFactoryAsync(string targetProjectPath, List<ParsedIconEntry> icons)
    {
        var chunkCount = (icons.Count + ChunkSize - 1) / ChunkSize;
        var sb = new StringBuilder();
        sb.AppendLine("// This code is auto generated. Do not modify.");
        sb.AppendLine("using System;");
        sb.AppendLine("using System.Diagnostics.CodeAnalysis;");
        sb.AppendLine("using AtomUI.Controls;");
        sb.AppendLine();
        sb.AppendLine($"namespace {PackageNamespace};");
        sb.AppendLine();
        sb.AppendLine($"public partial class {PackageName}IconProvider");
        sb.AppendLine("{");
        sb.AppendLine($"    private const int IconCount = {icons.Count};");
        sb.AppendLine($"    private const int IconChunkSize = {ChunkSize};");
        sb.AppendLine();
        sb.AppendLine($"    private static int GetIconIndex({PackageName}IconKind kind)");
        sb.AppendLine("    {");
        sb.AppendLine("        var index = (int)kind - 1;");
        sb.AppendLine("        if ((uint)index >= IconCount)");
        sb.AppendLine("        {");
        sb.AppendLine("            throw new ArgumentOutOfRangeException(nameof(kind), kind, null);");
        sb.AppendLine("        }");
        sb.AppendLine("        return index;");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]");
        sb.AppendLine($"    private static Type GetIconType({PackageName}IconKind kind)");
        sb.AppendLine("    {");
        sb.AppendLine("        var index = GetIconIndex(kind);");
        sb.AppendLine("        return GetIconTypeChunk(index / IconChunkSize, kind);");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]");
        sb.AppendLine($"    private static Type GetIconTypeChunk(int chunkIndex, {PackageName}IconKind kind)");
        sb.AppendLine("    {");
        sb.AppendLine("        return chunkIndex switch");
        sb.AppendLine("        {");
        for (var c = 0; c < chunkCount; c++)
        {
            sb.AppendLine($"            {c} => GetIconTypeChunk{c}(kind),");
        }
        sb.AppendLine("            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)");
        sb.AppendLine("        };");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine($"    private static Icon CreateIcon({PackageName}IconKind kind)");
        sb.AppendLine("    {");
        sb.AppendLine("        var index = GetIconIndex(kind);");
        sb.AppendLine("        return CreateIconChunk(index / IconChunkSize, kind);");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine($"    private static Icon CreateIconChunk(int chunkIndex, {PackageName}IconKind kind)");
        sb.AppendLine("    {");
        sb.AppendLine("        return chunkIndex switch");
        sb.AppendLine("        {");
        for (var c = 0; c < chunkCount; c++)
        {
            sb.AppendLine($"            {c} => CreateIconChunk{c}(kind),");
        }
        sb.AppendLine("            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)");
        sb.AppendLine("        };");
        sb.AppendLine("    }");

        for (var c = 0; c < chunkCount; c++)
        {
            var start = c * ChunkSize;
            var end = Math.Min(start + ChunkSize, icons.Count);

            sb.AppendLine();
            sb.AppendLine("    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]");
            sb.AppendLine($"    private static Type GetIconTypeChunk{c}({PackageName}IconKind kind)");
            sb.AppendLine("    {");
            sb.AppendLine("        return kind switch");
            sb.AppendLine("        {");
            for (var i = start; i < end; i++)
            {
                sb.AppendLine($"            {PackageName}IconKind.{icons[i].Id} => typeof({icons[i].Id}),");
            }
            sb.AppendLine("            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)");
            sb.AppendLine("        };");
            sb.AppendLine("    }");

            sb.AppendLine();
            sb.AppendLine($"    private static Icon CreateIconChunk{c}({PackageName}IconKind kind)");
            sb.AppendLine("    {");
            sb.AppendLine("        return kind switch");
            sb.AppendLine("        {");
            for (var i = start; i < end; i++)
            {
                sb.AppendLine($"            {PackageName}IconKind.{icons[i].Id} => new {icons[i].Id}(),");
            }
            sb.AppendLine("            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)");
            sb.AppendLine("        };");
            sb.AppendLine("    }");
        }

        sb.AppendLine("}");
        await File.WriteAllTextAsync(Path.Combine(targetProjectPath, $"{PackageName}IconProvider.Factory.g.cs"), sb.ToString(), Encoding.UTF8);
    }

    private static async Task EmitIconCatalogAsync(string targetProjectPath, List<ParsedIconEntry> icons)
    {
        var chunkCount = (icons.Count + ChunkSize - 1) / ChunkSize;
        var sb = new StringBuilder();
        sb.AppendLine("// This code is auto generated. Do not modify.");
        sb.AppendLine("using System;");
        sb.AppendLine("using System.Collections;");
        sb.AppendLine("using System.Collections.Generic;");
        sb.AppendLine("using AtomUI.Controls;");
        sb.AppendLine();
        sb.AppendLine($"namespace {PackageNamespace};");
        sb.AppendLine();
        sb.AppendLine("public readonly record struct IntIconInfo(");
        sb.AppendLine("    string Name,");
        sb.AppendLine("    string Category,");
        sb.AppendLine("    IconThemeType ThemeType,");
        sb.AppendLine("    IntIconKind Kind,");
        sb.AppendLine("    Type IconType,");
        sb.AppendLine("    Func<Icon> Creator,");
        sb.AppendLine("    bool HasDarkVariant);");
        sb.AppendLine();
        sb.AppendLine("public static class IntIconCatalog");
        sb.AppendLine("{");
        sb.AppendLine($"    private const int IconCount = {icons.Count};");
        sb.AppendLine($"    private const int IconChunkSize = {ChunkSize};");
        sb.AppendLine();
        for (var c = 0; c < chunkCount; c++)
        {
            sb.AppendLine($"    private static readonly Lazy<IntIconInfo[]> IconChunk{c} = new(CreateIconChunk{c});");
        }
        sb.AppendLine();
        sb.AppendLine("    private static readonly IReadOnlyList<IntIconInfo> Icons = new IconCatalogList();");
        sb.AppendLine();
        sb.AppendLine("    public static IReadOnlyList<IntIconInfo> GetIcons() => Icons;");
        sb.AppendLine();
        sb.AppendLine("    private sealed class IconCatalogList : IReadOnlyList<IntIconInfo>");
        sb.AppendLine("    {");
        sb.AppendLine("        public int Count => IconCount;");
        sb.AppendLine("        public IntIconInfo this[int index]");
        sb.AppendLine("        {");
        sb.AppendLine("            get");
        sb.AppendLine("            {");
        sb.AppendLine("                if ((uint)index >= IconCount) throw new ArgumentOutOfRangeException(nameof(index));");
        sb.AppendLine("                return GetIconChunk(index / IconChunkSize)[index % IconChunkSize];");
        sb.AppendLine("            }");
        sb.AppendLine("        }");
        sb.AppendLine("        public IEnumerator<IntIconInfo> GetEnumerator()");
        sb.AppendLine("        {");
        sb.AppendLine("            for (var i = 0; i < Count; i++) yield return this[i];");
        sb.AppendLine("        }");
        sb.AppendLine("        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    private static IntIconInfo[] GetIconChunk(int chunkIndex) => chunkIndex switch");
        sb.AppendLine("    {");
        for (var c = 0; c < chunkCount; c++)
        {
            sb.AppendLine($"        {c} => IconChunk{c}.Value,");
        }
        sb.AppendLine("        _ => throw new ArgumentOutOfRangeException(nameof(chunkIndex))");
        sb.AppendLine("    };");

        for (var c = 0; c < chunkCount; c++)
        {
            var start = c * ChunkSize;
            var end = Math.Min(start + ChunkSize, icons.Count);
            sb.AppendLine();
            sb.AppendLine($"    private static IntIconInfo[] CreateIconChunk{c}() => [");
            for (var i = start; i < end; i++)
            {
                var ic = icons[i];
                var themeType = ic.IsMonochrome ? "IconThemeType.Outlined" : "IconThemeType.MultiColor";
                var hasDark = ic.DarkSvg is not null ? "true" : "false";
                sb.AppendLine($"        new(\"{ic.Id}\", \"{ic.Category}\", {themeType}, IntIconKind.{ic.Id}, typeof({ic.Id}), static () => new {ic.Id}(), {hasDark}),");
            }
            sb.AppendLine("    ];");
        }

        sb.AppendLine("}");
        await File.WriteAllTextAsync(Path.Combine(targetProjectPath, $"{PackageName}IconCatalog.g.cs"), sb.ToString(), Encoding.UTF8);
    }

    private static async Task EmitGalleryRepositoryAsync(string galleryRepoOutputPath, List<ParsedIconEntry> icons)
    {
        var dir = Path.GetDirectoryName(galleryRepoOutputPath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var groups = icons.GroupBy(i => i.Category).OrderBy(g => g.Key, StringComparer.Ordinal).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("// This code is auto generated. Do not modify.");
        sb.AppendLine("#nullable enable");
        sb.AppendLine();
        sb.AppendLine("using System.Collections.Generic;");
        sb.AppendLine("using AtomUI.Controls;");
        sb.AppendLine("using AtomUI.Icons.Int;");
        sb.AppendLine();
        sb.AppendLine("namespace ThemeIntGallery.Models;");
        sb.AppendLine();
        sb.AppendLine("public partial class IconInfoRepository");
        sb.AppendLine("{");
        sb.AppendLine("    public IconInfoRepository()");
        sb.AppendLine("    {");
        sb.AppendLine("        Categories = [");
        foreach (var g in groups)
        {
            sb.AppendLine($"            \"{g.Key}\",");
        }
        sb.AppendLine("        ];");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    protected partial List<IconInfo> CreateIconInfos(string? category, IntIconThemeMode themeMode)");
        sb.AppendLine("    {");
        sb.AppendLine("        return category switch");
        sb.AppendLine("        {");
        foreach (var g in groups)
        {
            sb.AppendLine($"            \"{g.Key}\" => Create{g.Key}IconInfos(themeMode),");
        }
        sb.AppendLine("            _ => []");
        sb.AppendLine("        };");
        sb.AppendLine("    }");

        foreach (var g in groups)
        {
            sb.AppendLine();
            sb.AppendLine($"    private static List<IconInfo> Create{g.Key}IconInfos(IntIconThemeMode themeMode)");
            sb.AppendLine("    {");
            sb.AppendLine("        return [");
            foreach (var ic in g)
            {
                var themeType = ic.IsMonochrome ? "IconThemeType.Outlined" : "IconThemeType.MultiColor";
                sb.AppendLine($"            new IconInfo {{ Name = \"{ic.Id}\", Category = \"{ic.Category}\", ThemeType = {themeType}, IconType = typeof(AtomUI.Icons.Int.{ic.Id}), Creator = () => new AtomUI.Icons.Int.{ic.Id}() {{ ThemeMode = themeMode }} }},");
            }
            sb.AppendLine("        ];");
            sb.AppendLine("    }");
        }

        sb.AppendLine("}");
        await File.WriteAllTextAsync(galleryRepoOutputPath, sb.ToString(), Encoding.UTF8);
    }

    private static string EscapeString(string s)
    {
        return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", " ") + "\"";
    }

    private static string FormatRect(Rect r) => $"new Rect({Fmt(r.X)}, {Fmt(r.Y)}, {Fmt(r.Width)}, {Fmt(r.Height)})";

    private static string FormatMatrix(Matrix m) =>
        $"new Matrix({Fmt(m.M11)}, {Fmt(m.M12)}, {Fmt(m.M21)}, {Fmt(m.M22)}, {Fmt(m.M31)}, {Fmt(m.M32)})";

    private static string Fmt(double v)
    {
        if (Math.Abs(v) < 1e-12) v = 0;
        return v.ToString("G15", CultureInfo.InvariantCulture);
    }

    #endregion

    private sealed class GeneratorApplication : Application;

    private sealed record ManifestIconEntry(
        string Id,
        string Category,
        string UpstreamSet,
        string UpstreamSection,
        string UpstreamName,
        string LightFile,
        string? DarkFile);

    private sealed record ParsedIconEntry(
        string Id,
        string Category,
        string UpstreamSet,
        string UpstreamSection,
        string UpstreamName,
        ParsedSvgDoc LightSvg,
        ParsedSvgDoc? DarkSvg,
        bool IsMonochrome,
        Rect GeometryBounds,
        Rect CenteredLightViewBox,
        Rect? CenteredDarkViewBox);

    private sealed record ParsedSvgDoc(Rect ViewBox, List<ParsedLayer> Layers);

    private enum LayerShapeKind { Path, Rect, Ellipse, Polygon, Text }

    private sealed class ParsedLayer
    {
        public LayerShapeKind Kind { get; init; }
        public string? PathData { get; init; }
        public Rect? RectBounds { get; init; }
        public Point? Center { get; init; }
        public double RadiusX { get; init; }
        public double RadiusY { get; init; }
        public Point[]? Points { get; init; }
        public bool IsPolygonClosed { get; init; } = true;
        public string? Text { get; init; }
        public string? FontFamilyName { get; init; }
        public double TextX { get; init; }
        public double TextY { get; init; }
        public double FontSize { get; init; }
        public bool TextBold { get; init; }
        public string? TextAnchor { get; init; }
        public ParsedPaint? Fill { get; init; }
        public ParsedPaint? Stroke { get; init; }
        public double StrokeWidth { get; init; } = 1.0;
        public PenLineCap StrokeLineCap { get; init; } = PenLineCap.Flat;
        public PenLineJoin StrokeLineJoin { get; init; } = PenLineJoin.Miter;
        public double StrokeMiterLimit { get; init; } = 4.0;
        public double Opacity { get; init; } = 1.0;
        public Matrix? Transform { get; init; }
        public ParsedClipEntry[]? GroupClips { get; init; }
        public ParsedClipEntry[]? LocalClips { get; init; }
    }

    private sealed record ParsedPaint(uint? SolidArgb, ParsedGradient? Gradient);

    private sealed record ParsedGradient(
        bool IsRadial,
        double X1,
        double Y1,
        double X2,
        double Y2,
        double Cx,
        double Cy,
        double R,
        double Fx,
        double Fy,
        bool UserSpaceOnUse,
        Matrix Transform,
        List<ParsedStop> Stops);

    private sealed record ParsedStop(double Offset, uint Argb);

    private sealed record ParsedClipShape(string PathData, Matrix Transform, Rect? PlainRect)
    {
        public bool IsCanvasRect(Rect viewBox)
        {
            return PlainRect.HasValue &&
                   Transform.IsIdentity &&
                   Math.Abs(PlainRect.Value.X - viewBox.X) < 1e-4 &&
                   Math.Abs(PlainRect.Value.Y - viewBox.Y) < 1e-4 &&
                   Math.Abs(PlainRect.Value.Width - viewBox.Width) < 1e-4 &&
                   Math.Abs(PlainRect.Value.Height - viewBox.Height) < 1e-4;
        }
    }

    private sealed record ParsedClipEntry(string PathData, Matrix Transform);

    private sealed class InheritedStyle
    {
        public string Fill { get; init; } = "black";
        public string Stroke { get; init; } = "none";
        public double StrokeWidth { get; init; } = 1.0;
        public string StrokeLineCap { get; init; } = "butt";
        public string StrokeLineJoin { get; init; } = "miter";
        public double StrokeMiterLimit { get; init; } = 4.0;
        public string FillRule { get; init; } = "nonzero";
        public double FillOpacity { get; init; } = 1.0;
        public double StrokeOpacity { get; init; } = 1.0;
        public double Opacity { get; init; } = 1.0;
        public Matrix Transform { get; init; } = Matrix.Identity;
    }
}
