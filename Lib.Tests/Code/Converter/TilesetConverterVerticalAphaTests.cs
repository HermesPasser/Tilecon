using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon.Core.Imaging;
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
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_AlphaToMVTest(string backend)
        {
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.Alpha.Alpha_in.png"))[0];
            IImage AlphaOut = ImageFromResourceStream(backend, "Lib.Tests.Images.Alpha.Converter.Alpha_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, AlphaOut));
        }
    }
}