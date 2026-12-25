using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using tilecon.Core.Imaging;
using System.IO;
using tilecon.Core;

namespace tilecon.Tileset.Tests
{
    [TestClass()]
    public class TilesetExporterTests
    {
        private string dir;

        [TestInitialize()]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "tilecon-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
        }

        [TestCleanup()]
        public void TearDown()
        {
            if (Directory.Exists(dir))
                Directory.Delete(dir, true);
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void SaveTilesets_SingleBitmap(string backend)
        {
            using IImage bmp = Backends.Get(backend).Create(768, 768);
            string[] written = TilesetExporter.SaveTilesets(new[] { bmp }, Path.Combine(dir, "out.png"));

            CollectionAssert.AreEqual(new[] { Path.Combine(dir, "out.png") }, written);
            Assert.IsTrue(File.Exists(written[0]));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void SaveTilesets_PlayerSpriteIsPrefixed(string backend)
        {
            using IImage bmp = Backends.Get(backend).Create(144, 192);
            string[] written = TilesetExporter.SaveTilesets(new[] { bmp }, Path.Combine(dir, "hero.png"));

            CollectionAssert.AreEqual(new[] { Path.Combine(dir, "!$hero.png") }, written);
            Assert.IsTrue(File.Exists(written[0]));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void SaveTilesets_MultipleBitmaps(string backend)
        {
            using IImage bmp1 = Backends.Get(backend).Create(768, 768);
            using IImage bmp2 = Backends.Get(backend).Create(768, 768);
            string[] written = TilesetExporter.SaveTilesets(new[] { bmp1, bmp2 }, Path.Combine(dir, "out.png"));

            CollectionAssert.AreEqual(new[] { Path.Combine(dir, "out_1.png"), Path.Combine(dir, "out_2.png") }, written);
            foreach (var f in written)
                Assert.IsTrue(File.Exists(f));
        }

        [TestMethod()]
        public void SaveTilesets_EmptyWritesNothing()
        {
            Assert.AreEqual(0, TilesetExporter.SaveTilesets(new IImage[0], Path.Combine(dir, "out.png")).Length);
            Assert.AreEqual(0, Directory.GetFiles(dir).Length);
        }
    }
}
