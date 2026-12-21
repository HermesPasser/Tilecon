using tilecon.Core.Imaging;

namespace tilecon.Core.Skia
{
    /// <summary>Cross-platform image backend based on SkiaSharp.</summary>
    public sealed class SkiaBackend : IImageBackend
    {
        public static readonly SkiaBackend Instance = new SkiaBackend();

        public string Name => "SkiaSharp";

        public IImage Create(int width, int height) => new SkiaImage(width, height);

        public IImage Load(string path)
        {
            using FileStream fs = File.OpenRead(path);
            return SkiaImage.Decode(fs);
        }

        public IImage Load(Stream stream) => SkiaImage.Decode(stream);
    }
}
