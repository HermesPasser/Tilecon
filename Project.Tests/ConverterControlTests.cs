using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon;
using tilecon.Core;
using tilecon.Core.Drawing;
using tilecon.Core.Imaging;

namespace Project.Tests
{
    [TestClass]
    public class ConverterControlTests
    {
        [STATestMethod]
        public void Convert_ShowsTheConvertedTileset()
        {
            using var converter = new ConverterControl();
            converter.LoadTileset(ControlTestHelpers.Image("VX/VX_a5_in.png"));

            converter.Convert(SpriteMode.ALIGN_TOP_LEFT, Tileset.VX_Ace_A5);

            Assert.AreEqual(1, converter.ConvertedTilesets.Length);
            Assert.IsNotNull(converter.Find<PictureBox>("outputPictureBox").Image);
            Assert.AreEqual("1/1", converter.Find<Label>("labelMVPagesNumber").Text);

            using IImage expected = DrawingBackend.Instance.Load(ControlTestHelpers.Image("VX/Converter/VX_a5_out_success.png"));
            Assert.IsTrue(ImageEditor.IsEqual(expected, converter.ConvertedTilesets[0]));
        }
    }
}
