using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon;
using tilecon.Core;
using tilecon.Core.Drawing;
using tilecon.Core.Editor;
using tilecon.Core.Imaging;

namespace Project.Tests
{
    /// <summary>
    /// Drives the editor tab like the user does, without showing it: the control is
    /// created in the test, the tiles are clicked with PerformClick.
    /// </summary>
    [TestClass]
    public class EditorControlTests
    {
        private static EditorControl LoadEditor(string image, ITileset tileset)
        {
            var editor = new EditorControl();
            editor.LoadTileset(ControlTestHelpers.Image(image), tileset);
            editor.LoadGrid();
            return editor;
        }

        [STATestMethod]
        public void LoadGrid_CreatesTheInputAndOutputGrids()
        {
            using var editor = LoadEditor("VX/VX_a5_in.png", Tileset.VX_Ace_A5);

            // VX A5: 256x512 with 32px tiles; default output MV B-E: 768x768 with 48px tiles
            Assert.AreEqual(8 * 16, editor.Find<Panel>("inputPanel").Tiles().Length);
            Assert.AreEqual(16 * 16, editor.Find<Panel>("outputPanel").Tiles().Length);
        }

        [STATestMethod]
        public void ClickingAnInputTile_ShowsItInThePreview()
        {
            using var editor = LoadEditor("VX/VX_a5_in.png", Tileset.VX_Ace_A5);
            var preview = editor.Find<PictureBox>("pictureBoxPreview");
            Assert.IsNull(preview.Image);

            editor.Find<Panel>("inputPanel").Tiles()[0].PerformClick();

            Assert.IsNotNull(preview.Image);
        }

        [STATestMethod]
        public void ClickingAnOutputTile_PlacesTheSelectedTile_OrClearsItWithoutSelection()
        {
            using var editor = LoadEditor("VX/VX_a5_in.png", Tileset.VX_Ace_A5);
            Button[] output = editor.Find<Panel>("outputPanel").Tiles();

            editor.Find<Panel>("inputPanel").Tiles()[0].PerformClick();
            output[5].PerformClick();
            Assert.IsNotNull(output[5].BackgroundImage);

            editor.ClearPreview();
            Assert.IsNull(editor.Find<PictureBox>("pictureBoxPreview").Image);
            output[5].PerformClick();
            Assert.IsNull(output[5].BackgroundImage);
        }

        [STATestMethod]
        public void LoadGrid_KeepsTheModeChosenBefore()
        {
            using var editor = new EditorControl();
            editor.UpdateImage(SpriteMode.RESIZE);
            editor.LoadTileset(ControlTestHelpers.Image("VX/VX_a5_in.png"), Tileset.VX_Ace_A5);

            // The first load and a reload must both use the mode in the combo box
            for (int load = 0; load < 2; load++)
            {
                editor.LoadGrid();
                editor.Find<Panel>("inputPanel").Tiles()[0].PerformClick();

                using IImage img = DrawingBackend.Instance.Load(ControlTestHelpers.Image("VX/VX_a5_in.png"));
                using var expected = new EditorInput(Tileset.VX_Ace_A5, img) { Mode = SpriteMode.RESIZE };
                expected.Select(0);

                var preview = (Bitmap)editor.Find<PictureBox>("pictureBoxPreview").Image;
                Assert.IsTrue(ImageEditor.IsEqual(expected.SelectedTile, preview.ToImage()), $"load {load + 1}");
            }
        }

        [STATestMethod]
        public void SetOutputGrid_UsesTheSelectedOutputType()
        {
            using var editor = LoadEditor("VX/VX_a5_in.png", Tileset.VX_Ace_A5);

            editor.OutputComboBoxCurrentIndex = 3; // MV A5: 384x768
            editor.SetOutputGrid();

            Assert.AreEqual(8 * 16, editor.Find<Panel>("outputPanel").Tiles().Length);
        }

        /// <summary>Same steps as the Lib editor test that made the expected image.</summary>
        [STATestMethod]
        public void Save_WritesTheEditedTileset()
        {
            using var editor = LoadEditor("VX/VX_be_in.png", Tileset.VX_Ace_BE);
            Button[] output = editor.Find<Panel>("outputPanel").Tiles();

            editor.Find<Panel>("inputPanel").Tiles()[0].PerformClick();
            for (int i = 0; i < 10; i++) // Number of SpriteModes
            {
                editor.UpdateImage((SpriteMode)i);
                output[i].PerformClick();
            }
            output[^1].PerformClick();

            string file = Path.Combine(Path.GetTempPath(), $"tilecon-editor-{System.Guid.NewGuid():N}.png");
            try
            {
                editor.Save(file);
                using IImage saved = DrawingBackend.Instance.Load(file);
                using IImage expected = DrawingBackend.Instance.Load(ControlTestHelpers.Image("VX/Editor/VX_Out_MVBE.png"));
                Assert.IsTrue(ImageEditor.IsEqual(expected, saved));
            }
            finally
            {
                File.Delete(file);
            }
        }
    }
}
