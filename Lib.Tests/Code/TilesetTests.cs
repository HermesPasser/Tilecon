using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using tilecon.Core;

namespace tilecon.Tileset.Tests
{
    [TestClass()]
    public class TilesetTests
    {
        [TestMethod()]
        public void InputTilesets_HasNoMVTilesets()
        {
            foreach (var t in Core.Tileset.InputTilesets)
                Assert.IsFalse(Core.Tileset.IsMV(t), t.Name);
        }

        [TestMethod()]
        public void InputTilesets_HasNoDuplicates()
        {
            var names = Core.Tileset.InputTilesets.Select(t => t.Name).ToList();
            Assert.AreEqual(names.Count, names.Distinct().Count());
        }

        [TestMethod()]
        public void ShortName_OfTheMVTilesets()
        {
            Assert.AreEqual("A1-2", Core.Tileset.MV_A12.ShortName());
            Assert.AreEqual("A3", Core.Tileset.MV_A3.ShortName());
            Assert.AreEqual("A4", Core.Tileset.MV_A4.ShortName());
            Assert.AreEqual("A5", Core.Tileset.MV_A5.ShortName());
            Assert.AreEqual("B-E", Core.Tileset.MV_BE.ShortName());
            Assert.AreEqual("Character", Core.Tileset.MV_Other.ShortName());
        }

        [TestMethod()]
        public void ShortName_FallsBackToTheName()
        {
            Assert.AreEqual(Core.Tileset.VX_Ace_A12.Name, Core.Tileset.VX_Ace_A12.ShortName());
        }

        [TestMethod()]
        public void IsCustom_IgnoresTheTileSize()
        {
            Assert.IsTrue(Core.Tileset.IsCustom(Core.Tileset.Custom(0)));
            Assert.IsTrue(Core.Tileset.IsCustom(Core.Tileset.Custom(22)));
            Assert.IsFalse(Core.Tileset.IsCustom(Core.Tileset.VX_Ace_A12));
        }

        [TestMethod()]
        public void WithCustomSize_ReplacesOnlyCustomTilesets()
        {
            Assert.AreEqual(22, Core.Tileset.WithCustomSize(Core.Tileset.Custom(0), 22).TileSize());
            Assert.AreSame(Core.Tileset.VX_Ace_A12, Core.Tileset.WithCustomSize(Core.Tileset.VX_Ace_A12, 22));
        }

        [TestMethod()]
        public void InputTilesets_EndsWithTheCustomPlaceholder()
        {
            var last = Core.Tileset.InputTilesets[Core.Tileset.InputTilesets.Count - 1];
            Assert.AreEqual(Core.Tileset.Custom(0).Name, last.Name);
            Assert.AreEqual(0, last.TileSize());
        }
    }
}
