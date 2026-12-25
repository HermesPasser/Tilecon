using tilecon.Core.Imaging;

namespace tilecon.Core.Editor
{
    /// <summary>
    /// Output side of the tileset editor, without any UI: an MV tileset being built tile
    /// by tile.
    /// </summary>
    /// <remarks>
    /// A frontend shows <see cref="Tiles"/> in a <see cref="Columns"/> x <see cref="Rows"/>
    /// grid (see <see cref="TilePosition"/>), calls <see cref="Place(int, EditorInput)"/>
    /// when a cell is clicked and listens to <see cref="TileChanged"/> to redraw it.
    /// </remarks>
    public sealed class EditorOutput : IDisposable
    {
        private readonly IImageBackend backend;
        private readonly IImage?[] tiles;

        public ITileset Tileset { get; }

        /// <summary>Tile size in pixels.</summary>
        public int TileSize { get; }

        public int Columns { get; }
        public int Rows { get; }

        /// <summary>The placed tiles, row by row; null where nothing was placed.</summary>
        public IReadOnlyList<IImage?> Tiles => tiles;

        /// <summary>Raised with the index of the tile that changed.</summary>
        public event EventHandler<int>? TileChanged;

        /// <param name="tileset">Type of the output tileset; it must have a fixed size.</param>
        /// <param name="backend">Backend used to create the image of <see cref="ToTileset"/>.</param>
        public EditorOutput(ITileset tileset, IImageBackend backend)
        {
            if (tileset.SizeWidth() <= 0 || tileset.SizeHeight() <= 0 || tileset.TileSize() <= 0)
                throw new ConvertException($"The output tileset must have a fixed size, {tileset.TilesetName()} does not.");

            this.backend = backend;
            Tileset = tileset;
            TileSize = tileset.TileSize();
            Columns = tileset.SizeWidth() / TileSize;
            Rows = tileset.SizeHeight() / TileSize;
            tiles = new IImage?[Columns * Rows];
        }

        /// <summary>Position of a tile in the grid, in pixels.</summary>
        public (int X, int Y) TilePosition(int index)
            => (index % Columns * TileSize, index / Columns * TileSize);

        /// <summary>Put a copy of <paramref name="tile"/> at <paramref name="index"/>; null clears it.</summary>
        public void Place(int index, IImage? tile)
        {
            if (index < 0 || index >= tiles.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            tiles[index]?.Dispose();
            tiles[index] = tile is null ? null : Copy(tile);
            TileChanged?.Invoke(this, index);
        }

        /// <summary>Put the tile selected in <paramref name="input"/> at <paramref name="index"/>.</summary>
        /// <remarks>Does nothing when no tile is selected.</remarks>
        public void Place(int index, EditorInput input)
        {
            if (input.SelectedTile != null)
                Place(index, input.SelectedTile);
        }

        /// <summary>Exact copy, pixel by pixel (Crop would blend semi-transparent pixels).</summary>
        private static IImage Copy(IImage src)
        {
            IImage copy = src.CreateBlank(src.Width, src.Height);
            for (int y = 0; y < src.Height; y++)
                for (int x = 0; x < src.Width; x++)
                    copy.SetPixel(x, y, src.GetPixel(x, y));
            return copy;
        }

        /// <summary>Build the tileset image from the placed tiles.</summary>
        public IImage ToTileset()
        {
            IImage img = backend.Create(Tileset.SizeWidth(), Tileset.SizeHeight());
            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i] is IImage tile)
                {
                    var (x, y) = TilePosition(i);
                    img.Paste(tile, x, y, TileSize, TileSize);
                }
            }
            return img;
        }

        public void Dispose()
        {
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i]?.Dispose();
                tiles[i] = null;
            }
        }
    }
}
