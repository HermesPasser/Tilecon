using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon.Core.Imaging;
using tilecon.Tileset.Tests;
using tilecon.Core.Converter;
using tilecon.Core;

namespace tilecon.Tileset.Converter.Tests
{
    [TestClass()]
    public class TilesetConverterVXTests : TilesetTestBase
    {
        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_VX12ToMVTest(string backend)
        {
            converter = new TilesetConverterVX(Core.Tileset.VX_Ace_A12, SpriteMode.ALIGN_TOP_LEFT, false);
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.VX.VX_a12_in.png"))[0];
            IImage VXOut = ImageFromResourceStream(backend, "Lib.Tests.Images.VX.Converter.VX_a12_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, VXOut));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_VX3ToMVTest(string backend)
        {
            converter = new TilesetConverterVX(Core.Tileset.VX_Ace_A3, SpriteMode.ALIGN_TOP_LEFT, false);
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.VX.VX_a3_in.png"))[0];
            IImage VXOut = ImageFromResourceStream(backend, "Lib.Tests.Images.VX.Converter.VX_a3_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, VXOut));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_VX4ToMVTest(string backend)
        {
            converter = new TilesetConverterVX(Core.Tileset.VX_Ace_A4, SpriteMode.ALIGN_TOP_LEFT, false);
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.VX.VX_a4_in.png"))[0];
            IImage VXOut = ImageFromResourceStream(backend, "Lib.Tests.Images.VX.Converter.VX_a4_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, VXOut));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_VX5ToMVTest(string backend)
        {
            converter = new TilesetConverterVX(Core.Tileset.VX_Ace_A5, SpriteMode.ALIGN_TOP_LEFT, false);
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.VX.VX_a5_in.png"))[0];
            IImage VXOut = ImageFromResourceStream(backend, "Lib.Tests.Images.VX.Converter.VX_a5_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, VXOut));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Convert_VXBEToMVTest(string backend)
        {
            converter = new TilesetConverterVX(Core.Tileset.VX_Ace_BE, SpriteMode.ALIGN_TOP_LEFT, false);
            IImage converted = converter.ConvertToMV(ImageFromResourceStream(backend, "Lib.Tests.Images.VX.VX_be_in.png"))[0];
            IImage VXOut = ImageFromResourceStream(backend, "Lib.Tests.Images.VX.Converter.VX_be_out_success.png");
            Assert.IsTrue(ImageEditor.IsEqual(converted, VXOut));
        }
    }
}