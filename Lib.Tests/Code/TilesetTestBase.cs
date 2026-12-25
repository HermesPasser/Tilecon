using System.Reflection;
using System.IO;
using tilecon.Core.Converter;
using tilecon.Core.Imaging;

namespace tilecon.Tileset.Tests
{
    public class TilesetTestBase
    {
        public TilesetConverterBase converter;

        /// <summary>Load an embedded test image with the given backend.</summary>
        /// <param name="backend">A name from <see cref="Backends.Names"/>.</param>
        protected IImage ImageFromResourceStream(string backend, string imageName)
        {
            Assembly myAssembly = Assembly.GetExecutingAssembly();
            // The System.Drawing backend reads from the stream while the bitmap lives,
            // so the stream is not disposed here
            Stream stream = myAssembly.GetManifestResourceStream(imageName);
            return Backends.Get(backend).Load(stream);
        }
    }
}
