namespace tilecon.Core.Imaging
{
    /// <summary>Creates and loads images of one backend.</summary>
    public interface IImageBackend
    {
        /// <summary>Backend name, for logs and tests.</summary>
        string Name { get; }

        /// <summary>Create a new fully transparent image.</summary>
        IImage Create(int width, int height);

        /// <summary>Load an image file (PNG, BMP...).</summary>
        IImage Load(string path);

        /// <summary>Load an image from a stream (PNG, BMP...).</summary>
        IImage Load(Stream stream);
    }
}
