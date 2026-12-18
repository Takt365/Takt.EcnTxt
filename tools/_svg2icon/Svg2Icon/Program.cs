using SkiaSharp;
using Svg.Skia;

if (args.Length < 3)
{
    Console.Error.WriteLine("Usage: Svg2Icon <svg> <pngOut> <icoOut>");
    return 1;
}

var svgPath = args[0];
var pngPath = args[1];
var icoPath = args[2];

var svg = new SKSvg();
if (svg.Load(svgPath) is null)
    throw new InvalidOperationException("Failed to load SVG: " + svgPath);

var picture = svg.Picture ?? throw new InvalidOperationException("SVG has no picture");
var cull = picture.CullRect;
if (cull.Width <= 0 || cull.Height <= 0)
    throw new InvalidOperationException("Invalid SVG bounds");

RenderPng(picture, cull, 256, pngPath);

var sizes = new[] { 16, 32, 48, 256 };
var pngFrames = new List<byte[]>();
foreach (var size in sizes)
{
    using var ms = new MemoryStream();
    RenderPngToStream(picture, cull, size, ms);
    pngFrames.Add(ms.ToArray());
}

WritePngIco(icoPath, pngFrames);
Console.WriteLine($"OK png={pngPath} ico={icoPath}");
return 0;

static void RenderPng(SKPicture picture, SKRect cull, int size, string path)
{
    using var fs = File.Create(path);
    RenderPngToStream(picture, cull, size, fs);
}

static void RenderPngToStream(SKPicture picture, SKRect cull, int size, Stream stream)
{
    var info = new SKImageInfo(size, size, SKColorType.Rgba8888, SKAlphaType.Premul);
    using var surface = SKSurface.Create(info);
    var canvas = surface.Canvas;
    canvas.Clear(SKColors.Transparent);
    var scale = Math.Min(size / cull.Width, size / cull.Height);
    var dx = (size - cull.Width * scale) / 2f - cull.Left * scale;
    var dy = (size - cull.Height * scale) / 2f - cull.Top * scale;
    canvas.Translate(dx, dy);
    canvas.Scale(scale);
    canvas.DrawPicture(picture);
    using var image = surface.Snapshot();
    using var data = image.Encode(SKEncodedImageFormat.Png, 100)
        ?? throw new InvalidOperationException("PNG encode failed");
    data.SaveTo(stream);
}

static void WritePngIco(string path, List<byte[]> pngs)
{
    using var fs = File.Create(path);
    using var bw = new BinaryWriter(fs);
    bw.Write((ushort)0);
    bw.Write((ushort)1);
    bw.Write((ushort)pngs.Count);

    var offset = 6 + 16 * pngs.Count;
    var sizes = new[] { 16, 32, 48, 256 };
    for (var i = 0; i < pngs.Count; i++)
    {
        var w = sizes[i] >= 256 ? 0 : sizes[i];
        var h = sizes[i] >= 256 ? 0 : sizes[i];
        bw.Write((byte)w);
        bw.Write((byte)h);
        bw.Write((byte)0);
        bw.Write((byte)0);
        bw.Write((ushort)1);
        bw.Write((ushort)32);
        bw.Write(pngs[i].Length);
        bw.Write(offset);
        offset += pngs[i].Length;
    }

    foreach (var png in pngs)
        bw.Write(png);
}
