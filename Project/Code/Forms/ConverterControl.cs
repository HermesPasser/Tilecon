using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using tilecon.Core.Converter;
using tilecon.Core;

namespace tilecon
{
    /// <summary>
    /// Control from the convert tag from Tilecon
    /// </summary>

    public partial class ConverterControl : UserControl
    {
        private int bmpCurrentIndex;
        private Image inputTileset;
        private Bitmap[] convertedBitmaps = new Bitmap[0];

        public Bitmap[] ConvertedTilesets 
        {
            get => convertedBitmaps is null ? new Bitmap[0] : convertedBitmaps;
            private set => convertedBitmaps = (value is null ? new Bitmap[0] : value);
        }

        [Browsable(true), Category("Action"), Description("Fires when the convert button is clicked")]
        public event EventHandler ConvertButtonClickedEvent;

        protected virtual void OnConvertButtonClicked(EventArgs e)
            => ConvertButtonClickedEvent?.Invoke(this, e);

        /// <summary>
        /// Occurs when value from the Checked from the IgnoreAlpha changes
        /// </summary>
        [Description("Fires when the value from IgnoreAlpha is changed")]
        public event EventHandler IgnoreAlphaCheckedChanged;

        /// <summary>
        /// Default constructor
        /// </summary>
        public ConverterControl()
        {
            InitializeComponent();

            checkBoxIgnoreAlpha.CheckedChanged += IgnoreAlphaCheckedChanged;
            ChangeLang();
        }

        /// <summary>
        /// Value from the check box IgnoreAlpha 
        /// </summary>
        public bool IgnoreAlpha
        {
            get => checkBoxIgnoreAlpha.Checked;
            set => checkBoxIgnoreAlpha.Checked = value;
        }

        /// <summary>
        /// Loads the tileset
        /// </summary>
        /// <param name="filename"></param>
        public void LoadTileset(string filename)
        {
            if (string.IsNullOrEmpty(filename))
                throw new NullReferenceException($"{nameof(filename)} is null or empty");

            inputTileset = Image.FromFile(filename);
            pictureBoxInput.Image = inputTileset;
            Enable();
        }

        /// <summary>
        /// Updates the text from the MV's tileset type in the label
        /// </summary>
        /// <param name="tileset">Input tileset to the converter decide which MV kind should it be converted to</param>
        public void UpdateOutputLabel(ITileset tileset)
        {
            string name = TilesetConverterFactory.Create(tileset, default(SpriteMode), IgnoreAlpha)
                .OutputTileset.TilesetName();

            // TODO: get the substring from the tileset type then is MV instead
            if (name == Core.Tileset.MV_A12.Name)
            {
                labelMVTilesetName.Text = "A1-2";
            }
            else if (name == Core.Tileset.MV_A3.Name)
            {
                labelMVTilesetName.Text = "A3";
            }
            else if (name == Core.Tileset.MV_A4.Name)
            {
                labelMVTilesetName.Text = "A4";
            }
            else if (name == Core.Tileset.MV_A5.Name)
            {
                labelMVTilesetName.Text = "A5";
            }
            else if (name == Core.Tileset.MV_BE.Name || name == Core.Tileset.Custom(0).Name)
            {
                labelMVTilesetName.Text = "B-E";
            }
            else
            {
                // which situation we set to 'character'?
                labelMVTilesetName.Text = "Character";
            }
        }

        /// <summary>
        /// Converts the tileset to a RPG Maker MV tileset
        /// </summary>
        /// <param name="mode">Sprite mode</param>
        /// <param name="tileset">Input tileset type</param>
        public void Convert(SpriteMode mode, ITileset tileset)
        {
            UpdateOutputLabel(tileset);
            btnConvert.Text = Vocab.GetText("wait");
            try
            {
                TilesetConverterBase con = TilesetConverterFactory.Create(tileset, mode, IgnoreAlpha);

                // This msgbox was inside TilesetConverterBase.IsConvertible. I'm not sure
                // if my past intent was of only show the error when explicitly call for the 
                // base method
                if (!con.IsConvertible(inputTileset)) {
                    System.Windows.Forms.MessageBox.Show(Vocab.GetText("sizeNotMatchErrorMsg"));
                }

                convertedBitmaps = con.ConvertToMV(inputTileset);
            }
            catch (SizeException ex)
            {
                MessageBox.Show(this, Vocab.GetText(ex.Message));
            }
            catch (ConvertException ex)
            {
                MessageBox.Show(this, ex.Message);
                return;
            }

            System.Diagnostics.Debug.Assert(convertedBitmaps != null);
            if (convertedBitmaps.Length == 0)
            {
                btnConvert.Text = Vocab.GetText("converter");
                return;
            }

            outputPictureBox.Image = convertedBitmaps[0];
            btnNextImg.Enabled = btnPreviusImg.Enabled = false;
            btnTransparency.Enabled = true;

            btnNextImg.Enabled = btnPreviusImg.Enabled = convertedBitmaps.Length > 1 ? true : false;

            bmpCurrentIndex = 0;
            labelMVPagesNumber.Text = bmpCurrentIndex + 1 + "/" + convertedBitmaps.Length;
            btnConvert.Text = Vocab.GetText("converter");
        }

        /// <summary>
        /// Saves the converted tilesets
        /// </summary>
        public void SaveTilesets(string filename)
        {
            TilesetExporter.SaveTilesets(convertedBitmaps, filename);
        }

        /// <summary>
        /// Defines a color to be considered tranparent
        /// </summary>
        public void SetTransparentColor()
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                for (int i = 0; i < convertedBitmaps.Length; i++)
                    convertedBitmaps[i] = ImageEditor.SetColorAsAlpha(convertedBitmaps[i], colorDialog.Color);
                
                if (convertedBitmaps.Length > 0)
                    outputPictureBox.Image = convertedBitmaps[bmpCurrentIndex];
            }
        }

        /// <summary>
        /// Raises IgnoreAlphaCheckedChanged
        /// </summary>
        /// <param name="e">The event</param>
        protected virtual void OnIgnoreAlphaCheckedChanged(EventArgs e)
            => IgnoreAlphaCheckedChanged?.Invoke(this, e);

        private void Enable()
        {
            btnConvert.Enabled = true;
            checkBoxIgnoreAlpha.Enabled = true;

            // let it disabled if there is no converted images to add transparency
            if (convertedBitmaps.Length > 0)
                btnTransparency.Enabled = true;
        }

        private void NextImage()
        {
            if (++bmpCurrentIndex >= convertedBitmaps.Length)
                bmpCurrentIndex = 0;

            outputPictureBox.Image = convertedBitmaps[bmpCurrentIndex];
            labelMVPagesNumber.Text = bmpCurrentIndex + 1 + "/" + convertedBitmaps.Length;
        }

        private void PreviusImage()
        {
            if (--bmpCurrentIndex < 0)
                bmpCurrentIndex = convertedBitmaps.Length - 1;

            outputPictureBox.Image = convertedBitmaps[bmpCurrentIndex];
            labelMVPagesNumber.Text = bmpCurrentIndex + 1 + "/" + convertedBitmaps.Length;
        }

        internal void ChangeLang()
        {
            btnConvert.Text = Vocab.GetText("convert");
            btnTransparency.Text = Vocab.GetText("setTransparency");
            checkBoxIgnoreAlpha.Text = Vocab.GetText("ignoreAlpha");
            groupConversion.Text = Vocab.GetText("conversion");
        }

        private void btnConvert_Click(object sender, EventArgs e)
            => OnConvertButtonClicked(e);

        private void btnTransparency_Click(object sender, EventArgs e)
            => SetTransparentColor();

        private void btnPreviusImg_Click(object sender, EventArgs e)
            => PreviusImage();

        private void btnNextImg_Click(object sender, EventArgs e)
            => NextImage();

        private void checkBoxIgnoreAlpha_CheckedChanged(object sender, EventArgs e)
            => OnIgnoreAlphaCheckedChanged(e);
    }
}
