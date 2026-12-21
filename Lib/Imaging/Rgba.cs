namespace tilecon.Core.Imaging
{
    /// <summary>A non-premultiplied 8 bits per channel color.</summary>
    public readonly record struct Rgba(byte R, byte G, byte B, byte A)
    {
        /// <summary>Fully transparent black, the color of a blank image.</summary>
        public static readonly Rgba Transparent = new Rgba(0, 0, 0, 0);

        public static readonly Rgba White = new Rgba(255, 255, 255, 255);

        /// <summary>Create from a 0xAARRGGBB value.</summary>
        public static Rgba FromArgb(uint argb)
            => new Rgba((byte)(argb >> 16), (byte)(argb >> 8), (byte)argb, (byte)(argb >> 24));

        /// <summary>The color as a 0xAARRGGBB value.</summary>
        public uint ToArgb() => (uint)A << 24 | (uint)R << 16 | (uint)G << 8 | B;

        public override string ToString() => $"#{ToArgb():X8}";
    }
}
