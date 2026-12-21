using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using tilecon.Core.Imaging;

namespace tilecon.Core.Drawing
{
    /// <summary><see cref="IImage"/> backed by a System.Drawing <see cref="System.Drawing.Bitmap"/> (Windows only).</summary>
    public sealed class DrawingImage : IImage
    {
        /// <summary>The wrapped bitmap, e.g. to show it in a WinForms control.</summary>
        public Bitmap Bitmap { get; }

        public DrawingImage(Bitmap bitmap)
        {
            Bitmap = bitmap ?? throw new ArgumentNullException(nameof(bitmap));
        }

        public int Width => Bitmap.Width;
        public int Height => Bitmap.Height;

        public Rgba GetPixel(int x, int y)
        {
            Color c = Bitmap.GetPixel(x, y);
            return new Rgba(c.R, c.G, c.B, c.A);
        }

        public void SetPixel(int x, int y, Rgba color)
            => Bitmap.SetPixel(x, y, Color.FromArgb(color.A, color.R, color.G, color.B));

        public IImage CreateBlank(int width, int height) => new DrawingImage(new Bitmap(width, height));

        public IImage Crop(int x, int y, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
                g.DrawImage(Bitmap, new Rectangle(0, 0, width, height), new Rectangle(x, y, width, height), GraphicsUnit.Pixel);
            return new DrawingImage(bmp);
        }

        public void Paste(IImage source, int x, int y, int width, int height)
        {
            using (Graphics g = Graphics.FromImage(Bitmap))
                g.DrawImage(source.ToBitmap(), x, y, new Rectangle(0, 0, width, height), GraphicsUnit.Pixel);
        }

        public IImage Stretch(int width, int height)
        {
            Bitmap result = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(result))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                // The +1 avoids the half pixel GDI+ leaves out in the last row and column
                g.DrawImage(Bitmap, 0, 0, width + 1, height + 1);
            }
            return new DrawingImage(result);
        }

        public void Save(string path) => Bitmap.Save(path, ImageFormat.Png);

        public void Save(Stream stream) => Bitmap.Save(stream, ImageFormat.Png);

        public void Dispose() => Bitmap.Dispose();
    }
}
