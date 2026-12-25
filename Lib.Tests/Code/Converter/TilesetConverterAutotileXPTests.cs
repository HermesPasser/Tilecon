using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon.Core.Imaging;
using tilecon.Tileset.Tests;
using tilecon.Core.Converter;
using tilecon.Core;

namespace tilecon.Tileset.Converter.Tests
{
    [TestClass()]
    public class TilesetConverterAutotileXPTests : TilesetTestBase
    {
        [TestInitialize]
        public void Initalize()
        {
            converter = new TilesetConverterAutotileXP(Core.Tileset.XP_Auto, SpriteMode.ALIGN_TOP_LEFT, false);
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_XPAutotileToMVTest(string backend)
        {
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.XP.XPAuto_in.png"))[0];
            IImage XPOut = ImageFromResourceStream(backend, "Lib.Tests.Images.XP.Converter.XPAuto_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, XPOut));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_XPAnimatedToMVTest(string backend)
        {
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.XP.XPAutoAnim_in.png"))[0];
            IImage XPOut = ImageFromResourceStream(backend, "Lib.Tests.Images.XP.Converter.XPAutoAnim_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, XPOut));
        }
    }
}