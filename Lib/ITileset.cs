namespace tilecon.Core
{
    public interface ITileset
    {
        /// <summary>Get the tileset name.</summary>
        /// <returns>Tileset name.</returns>
        string TilesetName();

        /// <summary>Get a short name for labels, such as "A1-2" for the MV tileset A1-2.</summary>
        /// <returns>The short name, or the full name when the tileset has none.</returns>
        string ShortName();

        /// <summary>Get the sprite size.</summary>
        /// <returns>Sprite size.</returns>
        byte TileSize();

        /// <summary>Get the tileset width.</summary>
        /// <returns>Tileset width.</returns>
        short SizeWidth();

        /// <summary>Get the tileset height.</summary>
        /// <returns>Tileset height.</returns>
        short SizeHeight();

        //TODO: add when move to cs8
        //string Name { get; set; }
        //string ToString() => Name;
    }   
}
