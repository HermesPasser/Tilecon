using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon.Core;
using tilecon.Core.Editor;
using tilecon.Core.Imaging;
using tilecon.Tileset.Tests;

namespace tilecon.Tileset.Editor.Tests
{
    /// <summary>
    /// Same cases as the WinForms editor tests (Tests/Code/Editor), run on the Lib
    /// editor with every backend available.
    /// </summary>
    [TestClass()]
    public class EditorTests : TilesetTestBase
    {
        private record Case(string Name, ITileset Input, string InputImage, ITileset Output, string Expected);

        private static readonly (string Name, ITileset Tileset)[] Outputs =
        {
            ("MVA12", Core.Tileset.MV_A12),
            ("MVA3", Core.Tileset.MV_A3),
            ("MVA4", Core.Tileset.MV_A4),
            ("MVA5", Core.Tileset.MV_A5),
            ("MVBE", Core.Tileset.MV_BE),
        };

        private static IEnumerable<Case> ToEveryOutput(string name, ITileset input, string inputImage, string expectedPrefix)
            => Outputs.Select(o => new Case($"{name}_{o.Name}", input, inputImage, o.Tileset, $"{expectedPrefix}{o.Name}.png"));

        private static readonly Case[] Cases = new[]
        {
            ToEveryOutput("Custom", Core.Tileset.Custom(22), "Custom.Custom22px_in.png", "Custom.Editor.Custom22px_out_"),
            ToEveryOutput("Alpha", Core.Tileset.Alpha, "Alpha.Alpha_in.png", "Alpha.Editor.Alpha_out_"),
            ToEveryOutput("R95", Core.Tileset.R95, "R95.95_in.bmp", "R95.Editor.95_out_"),
            ToEveryOutput("S97", Core.Tileset.S97, "S97.97_in.bmp", "S97.Editor.97_out_"),
            ToEveryOutput("R2kAB", Core.Tileset.R2k_2k3_AB, "R2k.R2k3_in.png", "R2k.Editor.R2k3_out_"),
            ToEveryOutput("R2kA", Core.Tileset.R2k_2k3_A, "R2k.R2k3_in.png", "R2k.Editor.R2k3_out_"),
            ToEveryOutput("R2kB", Core.Tileset.R2k_2k3_B, "R2k.R2k3_in.png", "R2k.Editor.R2k3_out_"),
            ToEveryOutput("XP", Core.Tileset.XP_Tile, "XP.XP_in.png", "XP.Editor.XP_Out_"),
            new[]
            {
                new Case("VX_A12", Core.Tileset.VX_Ace_A12, "VX.VX_a12_in.png", Core.Tileset.MV_A12, "VX.Editor.VX_Out_MVA12.png"),
                new Case("VX_A3", Core.Tileset.VX_Ace_A3, "VX.VX_a3_in.png", Core.Tileset.MV_A3, "VX.Editor.VX_Out_MVA3.png"),
                new Case("VX_A4", Core.Tileset.VX_Ace_A4, "VX.VX_a4_in.png", Core.Tileset.MV_A4, "VX.Editor.VX_Out_MVA4.png"),
                new Case("VX_A5", Core.Tileset.VX_Ace_A5, "VX.VX_a5_in.png", Core.Tileset.MV_A5, "VX.Editor.VX_Out_MVA5.png"),
                new Case("VX_BE", Core.Tileset.VX_Ace_BE, "VX.VX_be_in.png", Core.Tileset.MV_BE, "VX.Editor.VX_Out_MVBE.png"),
            },
        }.SelectMany(c => c).ToArray();

        public static IEnumerable<object[]> Data
            => from b in Backends.Available from c in Cases select new object[] { b.Name, c.Name };

        private IImage Load(string backend, string name)
            => ImageFromResourceStream(backend, "Lib.Tests.Images." + name);

        /// <summary>
        /// What the expected images were made with: select the first tile, place it in the
        /// first 10 cells with each SpriteMode, then in the last cell.
        /// </summary>
        [TestMethod()]
        [DynamicData(nameof(Data))]
        public void Editor_PlaceFirstTileWithEveryMode(string backend, string caseName)
        {
            Case c = Cases.Single(x => x.Name == caseName);
            using var input = new EditorInput(c.Input, Load(backend, c.InputImage));
            using var output = new EditorOutput(c.Output, Backends.Get(backend));

            input.Select(0);
            for (int i = 0; i < 10; i++) // Number of SpriteModes
            {
                input.Mode = (SpriteMode)i;
                output.Place(i, input);
            }
            output.Place(output.Tiles.Count - 1, input);

            using IImage result = output.ToTileset();
            Assert.IsTrue(ImageEditor.IsEqual(Load(backend, c.Expected), result), $"{caseName} with {backend}");
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Input_SplitsTheImageInTiles(string backend)
        {
            // Custom 22px: the grid comes from the image size
            using IImage img = Load(backend, "Custom.Custom22px_in.png");
            using var input = new EditorInput(Core.Tileset.Custom(22), img);

            Assert.AreEqual(22, input.TileSize);
            Assert.AreEqual((img.Width + 21) / 22, input.Columns);
            Assert.AreEqual((img.Height + 21) / 22, input.Rows);
            Assert.AreEqual(input.Columns * input.Rows, input.Tiles.Count);
            Assert.AreEqual((22, 0), input.TilePosition(1));
            Assert.AreEqual((0, 22), input.TilePosition(input.Columns));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Input_TileSizeZeroThrows(string backend)
        {
            using IImage img = Backends.Get(backend).Create(48, 48);
            var ex = Assert.ThrowsException<SizeException>(() => new EditorInput(Core.Tileset.Custom(0), img));
            Assert.AreEqual("sizeIsZeroErrorMsg", ex.Message);
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Input_ImageSmallerThanTheTilesetThrows(string backend)
        {
            using IImage img = Backends.Get(backend).Create(32, 32);
            var ex = Assert.ThrowsException<SizeException>(() => new EditorInput(Core.Tileset.VX_Ace_A5, img));
            Assert.AreEqual("sizeNotMatchErrorMsg", ex.Message);
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Input_SelectionAndModeRaiseSelectionChanged(string backend)
        {
            using var input = new EditorInput(Core.Tileset.VX_Ace_A5, Load(backend, "VX.VX_a5_in.png"));
            int raised = 0;
            input.SelectionChanged += (_, _) => raised++;

            Assert.IsNull(input.SelectedTile);
            input.Mode = SpriteMode.RESIZE; // no selection: nothing to update
            Assert.AreEqual(0, raised);

            input.Select(3);
            Assert.AreEqual(1, raised);
            Assert.AreEqual(3, input.SelectedIndex);
            Assert.AreEqual(48, input.SelectedTile!.Width);

            input.Mode = SpriteMode.ALIGN_MIDDLE_CENTER;
            Assert.AreEqual(2, raised);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => input.Select(input.Tiles.Count));
        }

        [TestMethod()]
        public void Output_TilesetWithoutFixedSizeThrows()
        {
            Assert.ThrowsException<ConvertException>(() => new EditorOutput(Core.Tileset.XP_Tile, Backends.Available.First()));
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Output_PlaceKeepsACopyAndRaisesTileChanged(string backend)
        {
            IImageBackend b = Backends.Get(backend);
            using var output = new EditorOutput(Core.Tileset.MV_A5, b);
            Assert.AreEqual(8, output.Columns);
            Assert.AreEqual(16, output.Rows);

            var changed = new List<int>();
            output.TileChanged += (_, i) => changed.Add(i);

            var red = new Rgba(255, 0, 0, 255);
            IImage tile = b.Create(48, 48);
            tile.SetPixel(0, 0, red);
            output.Place(9, tile);
            tile.Dispose(); // the output keeps its own copy

            Assert.AreEqual(red, output.Tiles[9]!.GetPixel(0, 0));
            using (IImage result = output.ToTileset())
            {
                Assert.AreEqual(384, result.Width);
                Assert.AreEqual(768, result.Height);
                var (x, y) = output.TilePosition(9);
                Assert.AreEqual((48, 48), (x, y));
                Assert.AreEqual(red, result.GetPixel(x, y));
            }

            output.Place(9, (IImage?)null);
            Assert.IsNull(output.Tiles[9]);
            CollectionAssert.AreEqual(new[] { 9, 9 }, changed);
        }

        [TestMethod()]
        [DynamicData(nameof(Backends.Names), typeof(Backends))]
        public void Output_PlaceWithoutSelectionClearsTheTile(string backend)
        {
            using var input = new EditorInput(Core.Tileset.VX_Ace_A5, Load(backend, "VX.VX_a5_in.png"));
            using var output = new EditorOutput(Core.Tileset.MV_A5, Backends.Get(backend));
            int raised = 0;
            input.SelectionChanged += (_, _) => raised++;

            input.Select(0);
            output.Place(0, input);
            Assert.IsNotNull(output.Tiles[0]);

            input.ClearSelection();
            Assert.AreEqual(2, raised);
            Assert.AreEqual(-1, input.SelectedIndex);
            Assert.IsNull(input.SelectedTile);

            output.Place(0, input);
            Assert.IsNull(output.Tiles[0]);
        }
    }
}
