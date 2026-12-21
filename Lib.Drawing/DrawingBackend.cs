using System.Drawing;
using tilecon.Core.Imaging;

namespace tilecon.Core.Drawing
{
    /// <summary>System.Drawing image backend (Windows only).</summary>
    public sealed class DrawingBackend : IImageBackend
    {
        public static readonly DrawingBackend Instance = new DrawingBackend();

        public string Name => "System.Drawing";

        public IImage Create(int width, int height) => new DrawingImage(new Bitmap(width, height));

        public IImage Load(string path) => new DrawingImage(ToBitmap(Image.FromFile(path)));

        public IImage Load(Stream stream) => new DrawingImage(new Bitmap(stream));

        private static Bitmap ToBitmap(Image img) => img as Bitmap ?? new Bitmap(img);
    }

    public static class DrawingImageExtensions
    {
        /// <summary>Wrap the bitmap as an <see cref="IImage"/>.</summary>
        public static DrawingImage ToImage(this Bitmap bitmap) => new DrawingImage(bitmap);

        /// <summary>
        /// Get a System.Drawing bitmap of the image: the wrapped one for a <see cref="DrawingImage"/>,
        /// a pixel by pixel copy for other backends.
        /// </summary>
        public static Bitmap ToBitmap(this IImage image)
        {
            if (image is DrawingImage d)
                return d.Bitmap;

            Bitmap bmp = new Bitmap(image.Width, image.Height);
            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Rgba c = image.GetPixel(x, y);
                    bmp.SetPixel(x, y, Color.FromArgb(c.A, c.R, c.G, c.B));
                }
            }
            return bmp;
        }
    }
}
