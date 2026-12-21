using tilecon.Core.Imaging;

namespace tilecon.Core
{
    /// <summary>Writes converted tilesets to disk.</summary>
    public static class TilesetExporter
    {
        /// <summary>Prefix RPG Maker MV uses for single, non-offset character sprites.</summary>
        public const string PlayerSpritePrefix = "!$";

        /// <summary>Save the converted tilesets.</summary>
        /// <remarks>
        /// A single bitmap is saved in <paramref name="filename"/> (prefixed with "!$" if it
        /// is a character sprite). Multiple bitmaps are saved as "name_1.png", "name_2.png"...
        /// in the same directory.
        /// </remarks>
        /// <param name="bitmaps">Converted tilesets.</param>
        /// <param name="filename">Path chosen by the user.</param>
        /// <returns>The paths of the written files.</returns>
        public static string[] SaveTilesets(IImage[] bitmaps, string filename)
        {
            if (bitmaps is null || bitmaps.Length == 0)
                return Array.Empty<string>();

            string dir = Path.GetDirectoryName(filename) ?? string.Empty;

            if (bitmaps.Length == 1)
            {
                if (IsPlayerSprite(bitmaps[0]))
                    filename = Path.Combine(dir, PlayerSpritePrefix + Path.GetFileName(filename));

                bitmaps[0].Save(filename);
                return new[] { filename };
            }

            string baseName = Path.Combine(dir, Path.GetFileNameWithoutExtension(filename));
            string[] written = new string[bitmaps.Length];
            for (int i = 0; i < bitmaps.Length; i++)
            {
                written[i] = $"{baseName}_{i + 1}.png";
                bitmaps[i].Save(written[i]);
            }
            return written;
        }

        /// <summary>Checks if the bitmap has the size of a MV character sprite.</summary>
        /// <param name="bmp">Bitmap to be checked.</param>
        /// <returns>True if the bitmap is a character (player sprite).</returns>
        public static bool IsPlayerSprite(IImage bmp)
            => (bmp.Width == 48 && bmp.Height == 64) || (bmp.Width == 144 && bmp.Height == 192);
    }
}
