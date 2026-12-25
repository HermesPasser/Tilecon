using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon.Core.Imaging;
using tilecon.Tileset.Tests;
using tilecon.Core.Converter;
using tilecon.Core;

namespace tilecon.Tileset.Converter.Tests
{
    [TestClass()]
    public class TilesetConverterCustomTests : TilesetTestBase
    {
         [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_CustomToMVTest(string backend)
        {
            converter = new TilesetConverterCustom(Core.Tileset.Custom(22), SpriteMode.ALIGN_TOP_LEFT, false);
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.Custom.Custom22px_in.png"))[0];
            IImage AlphaOut = ImageFromResourceStream(backend, "Lib.Tests.Images.Custom.Converter.Custom22px_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, AlphaOut));
        }
    }
}