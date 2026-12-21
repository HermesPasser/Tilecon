using tilecon.Core.Imaging;
using static tilecon.Core.ImageEditor;

namespace tilecon.Core.Converter
{
    /// <summary>Converter class for vertical tilesets.</summary>
    public class TilesetConverterVertical : TilesetConverterBase
    {
        /// <summary>The empty constructor of the class to allow it to be inherited.</summary>
        public TilesetConverterVertical() { }

        /// <summary>Default constructor.</summary>
        /// <param name="inputMaker">Tileset type to be converted</param>
        /// <param name="mode">Mode how sprites should be pasted into the converted image.</param>
        /// <param name="ignoreAlpha">Flag to ignore empty sprites.</param>
        public TilesetConverterVertical(ITileset inputMaker, SpriteMode mode, bool ignoreAlpha) : base(inputMaker, mode, ignoreAlpha) { }

        /// <summary>Call the protected GetSprites to be callsed by TilesetConverterVX</summary>
        /// <param name="img">Image to be slip.</param>
        /// <returns></returns>
        public List<IImage> GetSpritesInRows(IImage img)
        {
            return GetSprites(img);
        }

        /// <summary>Split the image in various sprites.</summary>
        /// <param name="img">Image to be slip.</param>
        /// <returns>A list of sprites.</returns>
        protected override List<IImage> GetSprites(IImage img)
        {
            int spriteSize = inputTileset.TileSize();
            List<IImage> sprites = new List<IImage>();

            // starts with 'y'
            for (int y = 0, i = 0; y < img.Height; y += spriteSize)
                for (int x = 0; x < img.Width; x += spriteSize, i++)
                    sprites.Add(Crop(img, x, y, spriteSize, spriteSize));
            return RemoveAlphaSprites(sprites);
        }

        /// <summary>Converter the image to MV tileset.</summary>
        /// <param name="img">Image to be converted</param>
        /// <returns>An array of bitmaps converteds to MV tileset.</returns>
        public override IImage[] ConvertToMV(IImage img)
        {
            if (!IsConvertible(img)) 
                return new IImage[0];

            List<IImage> images = new List<IImage>();
            List<IImage> sprites = GetSprites(img);

            int i = 0;

            while (i < sprites.Count)
            {
                IImage tempBmp = GetOutputImage(img); //Draw image
                i = PasteEachSpriteHorizontal(tempBmp, sprites, 0, 0, tempBmp.Height, tempBmp.Width / 2, i);
                i = PasteEachSpriteHorizontal(tempBmp, sprites, 0, tempBmp.Width / 2, tempBmp.Height, tempBmp.Width, i);   
                images.Add(tempBmp); //Add image to the list
            }
            return images.ToArray();
        }
    }
}
