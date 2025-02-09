using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;
using tilecon.Tileset.Tests;
using tilecon.Core.Converter;
using tilecon.Core;

namespace tilecon.Tileset.Converter.Tests
{
    [TestClass()]
    public class TilesetConverterCustomTests : TilesetTestBase
    {
         [TestMethod()]
        public void Convert_CustomToMVTest()
        {
            converter = new TilesetConverterCustom(Core.Tileset.Custom(22), SpriteMode.ALIGN_TOP_LEFT, false);
            Bitmap converted = converter.ConvertToMV(BitmapFromResourceStream("Lib.Tests.Images.Custom.Custom22px_in.png"))[0];
            Bitmap AlphaOut = BitmapFromResourceStream("Lib.Tests.Images.Custom.Converter.Custom22px_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, AlphaOut));
        }
    }
}