using System;
using System.ComponentModel;
using System.Windows.Forms;
using tilecon.Tileset.Editor;
using tilecon.Core;
using tilecon.Core.Drawing;
using tilecon.Core.Editor;
using tilecon.Core.Imaging;

namespace tilecon
{
    /// <summary>Tileset RM<x> to RMMV</x>editor control</summary>
    /// <remarks>
    /// The editor state lives in the Lib (EditorInput, EditorOutput); this control only
    /// shows it with a <see cref="TileGrid"/> for each side.
    /// </remarks>
    public partial class EditorControl : UserControl
    {
        private EditorInput input;
        private EditorOutput output;
        private TileGrid inputGrid;
        private TileGrid outputGrid;
        private ITileset mvTilesetType;
        private string originFilename;
        private byte customSpriteSize;
        // Last mode chosen by the user, given to each new input
        private SpriteMode mode = SpriteMode.ALIGN_TOP_LEFT;

        [Description("add...")]
        public event EventHandler TilesetLoaded;

        protected virtual void OnTilesetLoaded(EventArgs e)
        {
            TilesetLoaded?.Invoke(this, e);
        }

        /// <summary>Default constructor.</summary>
        public EditorControl()
        {
            InitializeComponent();
            cbOutput.SelectedIndex = 4;
            ChangeLang();
        }

        /// <summary>Clear the preview PictureBox.</summary>
        public void ClearPreview()
        {
            pictureBoxPreview.Image = null;
            input?.ClearSelection();
        }

        /// <summary>Saves the edited tileset</summary>
        /// <param name="filename">the file name</param>
        public void Save(string filename)
        {
            if (output == null)
                return;

            using IImage img = output.ToTileset();
            img.Save(filename);
        }

        public void LoadTileset(string originTilesetFilename, ITileset originTileset)
        {
            btnSetInputTileset.Enabled = true;
            mvTilesetType = originTileset;
            originFilename = originTilesetFilename;
        }

        /// <summary>Stores the value to set Maker.Custom.SPRITE_SIZE when generete the grid.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public byte CustomSpriteSize
        {
            set => customSpriteSize = value;
            get => customSpriteSize;
        }

        public void LoadGrid()
        {
            if (Core.Tileset.IsCustom(mvTilesetType))
            {
                if (customSpriteSize == 0)
                {
                    MessageBox.Show(Vocab.GetText("sizeIsZeroErrorMsg"));
                    return;
                }
                mvTilesetType = Core.Tileset.WithCustomSize(mvTilesetType, customSpriteSize);
            }

            pictureBoxPreview.Image = null;

            // The input keeps its own copy of each tile, so the file is not kept open
            using IImage img = DrawingBackend.Instance.Load(originFilename);
            try
            {
                SetInput(new EditorInput(mvTilesetType, img));
                SetOutputGrid();
            }
            catch (SizeException ex)
            {
                // SizeException messages are Vocab keys
                MessageBox.Show(Vocab.GetText(ex.Message));
            }
            catch (ConvertException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SetInput(EditorInput newInput)
        {
            // The grid shows the images of the input: dispose it first
            pictureBoxPreview.Image = null;
            inputGrid?.Dispose();
            input?.Dispose();

            input = newInput;
            input.Mode = mode;
            inputGrid = new TileGrid(inputPanel, input.Tiles.Count, input.TileSize, input.TilePosition);
            for (int i = 0; i < input.Tiles.Count; i++)
                inputGrid.SetImage(i, input.Tiles[i]);

            inputGrid.TileClicked += (sender, index) => input.Select(index);
            input.SelectionChanged += (sender, e) => pictureBoxPreview.Image = input.SelectedTile?.ToBitmap();
        }

        /// <summary>Update the input tileset image.</summary>
        /// <param name="mode"></param>
        public void UpdateImage(SpriteMode mode)
        {
            this.mode = mode;
            if (input != null)
                input.Mode = mode;
        }

        /// <summary>Set up the output grid with the selected mv tileset type.</summary>
        public void SetOutputGrid()
        {
            ITileset tileset;

            switch (cbOutput.SelectedIndex)
            {
                case 0: tileset = Core.Tileset.MV_A12; break;
                case 1: tileset = Core.Tileset.MV_A3; break;
                case 2: tileset = Core.Tileset.MV_A4; break;
                case 3: tileset = Core.Tileset.MV_A5; break;
                case 4:
                default: tileset = Core.Tileset.MV_BE; break;
            }

            // The grid shows the images of the output: dispose it first
            outputGrid?.Dispose();
            output?.Dispose();

            output = new EditorOutput(tileset, DrawingBackend.Instance);
            outputGrid = new TileGrid(outputPanel, output.Tiles.Count, output.TileSize, output.TilePosition);

            outputGrid.TileClicked += (sender, index) =>
            {
                if (input != null)
                    output.Place(index, input);
            };
            output.TileChanged += (sender, index) => outputGrid.SetImage(index, output.Tiles[index]);
        }

        internal void ChangeLang()
        { 

            btnSetInputTileset.Text = Vocab.GetText("setTileset");
            btnClearPreview.Text = Vocab.GetText("clearSelectedTile");
            btnClearAndSet.Text = Vocab.GetText("clearAndSetTileset");
        }

        /// <summary>Defines the value of the CheckBox that shows the output tileset type (0: A1-2, 1: A3, 2: A4, 3: A5, 4: B-C).</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int OutputComboBoxCurrentIndex
        {
            set => cbOutput.SelectedIndex =  (value < cbOutput.Items.Count) 
                ? value 
                : OutputComboBoxCurrentIndex;
            get => cbOutput.SelectedIndex;
    }
		
        private void BtnClearAndSet_Click(object sender, EventArgs e)
            => SetOutputGrid();
        
        private void BtnClearPreview_Click(object sender, EventArgs e)
            => ClearPreview();

        private void BtnSetInputTileset_Click(object sender, EventArgs e)
        {
            OnTilesetLoaded(e);
            LoadGrid();
        }
    }
}
