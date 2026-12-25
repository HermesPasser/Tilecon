using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Project.Tests
{
    /// <summary>Find the controls by their designer name, so the app needs no changes.</summary>
    internal static class ControlTestHelpers
    {
        /// <summary>Path of a test image (copied from Lib.Tests/Images).</summary>
        public static string Image(string relativePath)
            => Path.Combine(AppContext.BaseDirectory, "Images", relativePath);

        public static T Find<T>(this Control parent, string name) where T : Control
            => (T)parent.Controls.Find(name, true).Single();

        /// <summary>The tile buttons of an editor grid, in tile order.</summary>
        public static Button[] Tiles(this Control panel)
            => panel.Controls.OfType<Button>().ToArray();
    }
}
