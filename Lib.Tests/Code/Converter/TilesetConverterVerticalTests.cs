using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon.Core.Imaging;
using tilecon.Tileset.Tests;
using tilecon.Core.Converter;
using tilecon.Core;

namespace tilecon.Tileset.Converter.Tests
{
    [TestClass()]
    public class TilesetConverterVerticalTests : TilesetTestBase
    {
        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_R95ToMVTest(string backend)
        {
            converter = new TilesetConverterVertical(Core.Tileset.R95, SpriteMode.ALIGN_TOP_LEFT, false);
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.R95.95_in.bmp"))[0];
            IImage R95out = ImageFromResourceStream(backend, "Lib.Tests.Images.R95.Converter.95_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, R95out));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_S97ToMVTest(string backend)
        {
            converter = new TilesetConverterVertical(Core.Tileset.S97, SpriteMode.ALIGN_TOP_LEFT, false);
            IImage[] converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.S97.97_in.bmp"));
            IImage S97out1 = ImageFromResourceStream(backend, "Lib.Tests.Images.S97.Converter.97_out1_success.png");
            IImage S97out2 = ImageFromResourceStream(backend, "Lib.Tests.Images.S97.Converter.97_out2_success.png");

            bool isTrue = ImageEditor.IsEqual(converted[0], S97out1) && ImageEditor.IsEqual(converted[1], S97out2);
            Assert.IsTrue(isTrue);
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_XPToMVTest(string backend)
        {
            converter = new TilesetConverterVertical(Core.Tileset.XP_Tile, SpriteMode.ALIGN_TOP_LEFT, false);
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.XP.XP_in.png"))[0];
            IImage XPOut = ImageFromResourceStream(backend, "Lib.Tests.Images.XP.Converter.XP_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, XPOut));
        }
    }
}