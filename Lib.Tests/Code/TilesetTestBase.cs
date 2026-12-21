using System.Reflection;
using tilecon.Core.Drawing;
using tilecon.Core.Imaging;
using System.IO;
using tilecon.Core.Converter;

namespace tilecon.Tileset.Tests
{
    public class TilesetTestBase
    {
        public TilesetConverterBase converter;

        private Stream stream;

        ~TilesetTestBase()
        {
            if (stream != null)
                stream.Close();
        }

        protected IImage ImageFromResourceStream(string imageName)
        {
            Assembly myAssembly = Assembly.GetExecutingAssembly();
            stream = myAssembly.GetManifestResourceStream(imageName);
            return DrawingBackend.Instance.Load(stream);
        }
    }
}
