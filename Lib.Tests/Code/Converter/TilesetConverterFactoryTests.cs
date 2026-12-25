using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using tilecon.Core;
using tilecon.Core.Converter;

namespace tilecon.Tileset.Converter.Tests
{
    [TestClass()]
    public class TilesetConverterFactoryTests
    {
        private static void AssertConverter(ITileset tileset, Type expected)
        {
            var con = TilesetConverterFactory.Create(tileset, SpriteMode.ALIGN_TOP_LEFT, false);
            Assert.AreEqual(expected, con.GetType(), tileset.TilesetName());
        }

        [TestMethod()]
        public void Create_ReturnsExpectedConverter()
        {
            AssertConverter(Core.Tileset.Alpha, typeof(TilesetConverterVerticalApha));
            AssertConverter(Core.Tileset.R95, typeof(TilesetConverterVertical));
            AssertConverter(Core.Tileset.S97, typeof(TilesetConverterVertical));
            AssertConverter(Core.Tileset.XP_Tile, typeof(TilesetConverterVertical));
            AssertConverter(Core.Tileset.XP_Auto, typeof(TilesetConverterAutotileXP));
            AssertConverter(Core.Tileset.R2k_2k3_A, typeof(TilesetConverterVerticalRM2K3));
            AssertConverter(Core.Tileset.R2k_2k3_B, typeof(TilesetConverterVerticalRM2K3));
            AssertConverter(Core.Tileset.R2k_2k3_AB, typeof(TilesetConverterVerticalRM2K3));
            AssertConverter(Core.Tileset.R2k_2k3_Auto, typeof(TilesetConverterVerticalRM2K3));
            AssertConverter(Core.Tileset.R2k_2k3_AnimObj, typeof(TilesetConverterVerticalRM2K3));
            AssertConverter(Core.Tileset.Custom(22), typeof(TilesetConverterCustom));
            AssertConverter(Core.Tileset.VX_Ace_A12, typeof(TilesetConverterVX));
            AssertConverter(Core.Tileset.VX_Ace_BE, typeof(TilesetConverterVX));
        }

        [TestMethod()]
        public void Create_SetsOutputTileset()
        {
            Assert.AreSame(Core.Tileset.MV_A12, TilesetConverterFactory.Create(Core.Tileset.VX_Ace_A12, SpriteMode.RESIZE, false).OutputTileset);
            Assert.AreSame(Core.Tileset.MV_A5, TilesetConverterFactory.Create(Core.Tileset.VX_Ace_A5, SpriteMode.RESIZE, false).OutputTileset);
            Assert.AreSame(Core.Tileset.MV_Other, TilesetConverterFactory.Create(Core.Tileset.R2k_2k3_AnimObj, SpriteMode.RESIZE, false).OutputTileset);
            Assert.AreSame(Core.Tileset.MV_BE, TilesetConverterFactory.Create(Core.Tileset.R95, SpriteMode.RESIZE, false).OutputTileset);
        }
    }
}
