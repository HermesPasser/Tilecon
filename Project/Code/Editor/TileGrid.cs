using System;
using System.Drawing;
using System.Windows.Forms;
using tilecon.Core.Drawing;
using tilecon.Core.Imaging;

namespace tilecon.Tileset.Editor
{
    /// <summary>
    /// WinForms view of a grid of the Lib editor (EditorInput or EditorOutput): one
    /// <see cref="TileButton"/> per tile, inside <c>parent</c>.
    /// </summary>
    internal sealed class TileGrid : IDisposable
    {
        private readonly Control parent;
        private readonly TileButton[] buttons;

        /// <summary>Raised with the index of the clicked tile.</summary>
        public event EventHandler<int> TileClicked;

        /// <param name="parent">Control that holds the buttons; its other controls are removed.</param>
        /// <param name="count">Number of tiles.</param>
        /// <param name="tileSize">Tile size in pixels.</param>
        /// <param name="position">Position of each tile, in pixels.</param>
        public TileGrid(Control parent, int count, int tileSize, Func<int, (int X, int Y)> position)
        {
            this.parent = parent;
            parent.Controls.Clear();
            buttons = new TileButton[count];

            for (int i = 0; i < count; i++)
            {
                var btn = new TileButton
                {
                    Size = new Size(tileSize + 1, tileSize + 1), // Add 1 in size of the sprite
                    Index = (ushort)i,
                };
                btn.Click += (sender, e) => TileClicked?.Invoke(this, ((TileButton)sender).Index);
                buttons[i] = btn;

                parent.Controls.Add(btn);
                var (x, y) = position(i);
                btn.Location = new Point(x, y);
            }
        }

        /// <summary>Show <paramref name="image"/> (null for none) in a tile.</summary>
        /// <remarks>The image is shown, not copied: it must live as long as it is shown.</remarks>
        public void SetImage(int index, IImage image)
            => buttons[index].BackgroundImage = image?.ToBitmap();

        public void Dispose()
        {
            parent.Controls.Clear();
            foreach (var btn in buttons)
                btn.Dispose();
        }
    }
}
