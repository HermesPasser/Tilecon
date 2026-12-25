using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tilecon.Core.Drawing;
using tilecon.Core.Imaging;
using tilecon.Core.Skia;

namespace tilecon.Tileset.Tests
{
    /// <summary>
    /// Image backends available on the current OS. Image tests take a backend name
    /// from <see cref="Names"/> so each one runs once per backend.
    /// </summary>
    public static class Backends
    {
        public static IEnumerable<IImageBackend> Available
        {
            get
            {
                yield return SkiaBackend.Instance;
                // System.Drawing.Common only works on Windows
                if (OperatingSystem.IsWindows())
                    yield return DrawingBackend.Instance;
            }
        }

        /// <summary>Data source for [DynamicData]: one row per available backend.</summary>
        public static IEnumerable<object[]> Names
            => Available.Select(b => new object[] { b.Name });

        public static IImageBackend Get(string name)
            => Available.FirstOrDefault(b => b.Name == name)
               ?? throw new AssertInconclusiveException($"{name} is not available on this OS");
    }
}
