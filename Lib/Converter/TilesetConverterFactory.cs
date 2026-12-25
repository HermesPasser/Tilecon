namespace tilecon.Core.Converter
{
    /// <summary>Picks the right converter for a given input tileset.</summary>
    public static class TilesetConverterFactory
    {
        /// <summary>Create the converter that handles the input tileset.</summary>
        /// <param name="inputTileset">Tileset type to be converted.</param>
        /// <param name="mode">Mode how sprites should be pasted into the converted image.</param>
        /// <param name="ignoreAlpha">Flag to ignore empty sprites.</param>
        /// <returns>The converter for the input tileset.</returns>
        public static TilesetConverterBase Create(ITileset inputTileset, SpriteMode mode, bool ignoreAlpha)
        {
            string name = inputTileset.TilesetName();

            if (name == Tileset.Alpha.Name)
                return new TilesetConverterVerticalApha(inputTileset, mode, ignoreAlpha);

            if (name == Tileset.R95.Name || name == Tileset.S97.Name || name == Tileset.XP_Tile.Name)
                return new TilesetConverterVertical(inputTileset, mode, ignoreAlpha);

            if (name == Tileset.XP_Auto.Name)
                return new TilesetConverterAutotileXP(inputTileset, mode, ignoreAlpha);

            // Before this factory existed the editor sent the 2000/2003 animated objects to
            // TilesetConverterVX while the converter sent them here. The editor only uses
            // SetModeInSprite, which behaves the same in both classes, so they were unified.
            if (inputTileset is Tileset t && Tileset.IsR2k_2k3(t))
                return new TilesetConverterVerticalRM2K3(inputTileset, mode, ignoreAlpha);

            if (Tileset.IsCustom(inputTileset))
                return new TilesetConverterCustom(inputTileset, mode, ignoreAlpha);

            return new TilesetConverterVX(inputTileset, mode, ignoreAlpha);
        }
    }
}
