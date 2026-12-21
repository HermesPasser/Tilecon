namespace tilecon.Core.Imaging
{
    /// <summary>
    /// An image the converters can work on. Each backend (System.Drawing on Windows,
    /// SkiaSharp elsewhere) implements it so the Lib does not depend on any of them.
    /// </summary>
    /// <remarks>
    /// The operations mirror the System.Drawing calls the converters were written with,
    /// so every backend must give the same pixels the System.Drawing one gives.
    /// </remarks>
    public interface IImage : IDisposable
    {
        /// <summary>Width in pixels.</summary>
        int Width { get; }

        /// <summary>Height in pixels.</summary>
        int Height { get; }

        /// <summary>Get the color of a pixel.</summary>
        Rgba GetPixel(int x, int y);

        /// <summary>Set the color of a pixel (no blending).</summary>
        void SetPixel(int x, int y, Rgba color);

        /// <summary>Create a new fully transparent image from the same backend.</summary>
        /// <param name="width">Width of the new image.</param>
        /// <param name="height">Height of the new image.</param>
        IImage CreateBlank(int width, int height);

        /// <summary>Copy an area of this image into a new image.</summary>
        /// <remarks>Areas outside of this image are transparent in the result.</remarks>
        IImage Crop(int x, int y, int width, int height);

        /// <summary>
        /// Draw the area (0, 0, width, height) of <paramref name="source"/> at (x, y) of this
        /// image, alpha blending it over the current pixels.
        /// </summary>
        void Paste(IImage source, int x, int y, int width, int height);

        /// <summary>Resize into a new image using nearest neighbor interpolation.</summary>
        IImage Stretch(int width, int height);

        /// <summary>Save the image as PNG.</summary>
        void Save(string path);

        /// <summary>Save the image as PNG.</summary>
        void Save(Stream stream);
    }
}
