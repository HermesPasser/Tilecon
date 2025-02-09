using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;
using tilecon.Tileset.Tests;
using tilecon.Core.Converter;
using tilecon.Core;

namespace tilecon.Tileset.Converter.Tests
{
    [TestClass()]
    public class TilesetConverterVerticalAphaTests : TilesetTestBase
    {
        [TestInitialize]
        public void Initalize()
        {
            converter = new TilesetConverterVerticalApha(Core.Tileset.Alpha, SpriteMode.ALIGN_TOP_LEFT, false);
        }

        [TestMethod()]
        public void Convert_AlphaToMVTest()
        {
            Bitmap converted = converter.ConvertToMV(BitmapFromResourceStream("Lib.Tests.Images.Alpha.Alpha_in.png"))[0];
            Bitmap AlphaOut = BitmapFromResourceStream("Lib.Tests.Images.Alpha.Converter.Alpha_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, AlphaOut));
        }
    }
}