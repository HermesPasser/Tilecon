using tilecon.Core.Converter;
using tilecon.Core.Imaging;

namespace tilecon.Core.Editor
{
    /// <summary>
    /// Input side of the tileset editor, without any UI: the tiles of the input image
    /// and the tile the user selected, with the chosen <see cref="SpriteMode"/> applied.
    /// </summary>
    /// <remarks>
    /// A frontend shows <see cref="Tiles"/> in a <see cref="Columns"/> x <see cref="Rows"/>
    /// grid (see <see cref="TilePosition"/>), calls <see cref="Select"/> when a tile is
    /// clicked and listens to <see cref="SelectionChanged"/> to update its preview.
    /// </remarks>
    public sealed class EditorInput : IDisposable
    {
        /// <summary>Size of <see cref="SelectedTile"/>: the tile size of the MV tilesets.</summary>
        // TODO: use the tile size of the output tileset instead
        private static readonly int SelectedTileSize = Core.Tileset.MV_A12.TileSize();

        private readonly IImage[] tiles;
        private SpriteMode mode = SpriteMode.ALIGN_TOP_LEFT;

        public ITileset Tileset { get; }

        /// <summary>Tile size in pixels.</summary>
        public int TileSize { get; }

        public int Columns { get; }
        public int Rows { get; }

        /// <summary>The tiles of the input image, row by row.</summary>
        public IReadOnlyList<IImage> Tiles => tiles;

        /// <summary>Index of the selected tile, -1 when there is none.</summary>
        public int SelectedIndex { get; private set; } = -1;

        /// <summary>
        /// The selected tile with <see cref="Mode"/> applied, ready to be placed in an
        /// <see cref="EditorOutput"/>. Null when no tile is selected.
        /// </summary>
        public IImage? SelectedTile { get; private set; }

        /// <summary>How the selected tile is placed (aligned or resized) in an MV tile.</summary>
        public SpriteMode Mode
        {
            get => mode;
            set
            {
                mode = value;
                UpdateSelectedTile();
            }
        }

        /// <summary>Raised when <see cref="SelectedTile"/> changes.</summary>
        public event EventHandler? SelectionChanged;

        /// <param name="tileset">Type of the input tileset.</param>
        /// <param name="image">The input tileset image.</param>
        /// <exception cref="SizeException">
        /// The tile size is zero or the image is smaller than the tileset; the message is
        /// a Vocab key.
        /// </exception>
        public EditorInput(ITileset tileset, IImage image)
        {
            Tileset = tileset;
            TileSize = tileset.TileSize();
            if (TileSize <= 0)
                throw new SizeException("sizeIsZeroErrorMsg");

            int width = tileset.SizeWidth();
            int height = tileset.SizeHeight();
            if (width == -1) width = image.Width;   // custom
            if (height == -1) height = image.Height; // XP and custom

            Columns = CeilDiv(width, TileSize);
            Rows = CeilDiv(height, TileSize);

            IImage[] all = ImageEditor.SplitImageInSprites(image, TileSize);
            int count = Columns * Rows;
            if (count > all.Length)
            {
                foreach (var t in all) t.Dispose();
                throw new SizeException("sizeNotMatchErrorMsg");
            }

            tiles = all[..count];
            foreach (var t in all[count..]) t.Dispose();
        }

        /// <summary>Position of a tile in the grid, in pixels.</summary>
        public (int X, int Y) TilePosition(int index)
            => (index % Columns * TileSize, index / Columns * TileSize);

        /// <summary>Select a tile of <see cref="Tiles"/>.</summary>
        public void Select(int index)
        {
            if (index < 0 || index >= tiles.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            SelectedIndex = index;
            UpdateSelectedTile();
        }

        /// <summary>
        /// Unselect the tile: placing it in an <see cref="EditorOutput"/> then clears the
        /// output tile.
        /// </summary>
        public void ClearSelection()
        {
            SelectedIndex = -1;
            SelectedTile?.Dispose();
            SelectedTile = null;
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateSelectedTile()
        {
            if (SelectedIndex == -1)
                return;

            TilesetConverterBase con = TilesetConverterFactory.Create(Tileset, mode, false);
            IImage? old = SelectedTile;
            SelectedTile = con.SetModeInSprite(tiles[SelectedIndex], SelectedTileSize);
            // SetModeInSprite always returns a new image
            old?.Dispose();

            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        private static int CeilDiv(int a, int b) => (a + b - 1) / b;

        public void Dispose()
        {
            foreach (var t in tiles) t.Dispose();
            SelectedTile?.Dispose();
            SelectedTile = null;
        }
    }
}
