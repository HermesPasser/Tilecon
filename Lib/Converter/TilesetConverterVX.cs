using tilecon.Core.Imaging;
using static tilecon.Core.ImageEditor;

namespace tilecon.Core.Converter
{
    /// <summary>Converter class for vx tilesets.</summary>
    public class TilesetConverterVX : TilesetConverterBase
    {
        /// <summary>Default constructor.</summary>
        /// <param name="inputTilesetImpl">Tileset type to be converted</param>
        /// <param name="mode">Mode how sprites should be pasted into the converted image.</param>
        /// <param name="ignoreAlpha">Flag to ignore empty sprites.</param>
        public TilesetConverterVX(ITileset inputTilesetImpl, SpriteMode mode, bool ignoreAlpha) : base(inputTilesetImpl, mode, ignoreAlpha) { }

        /// <summary>Split the image in various sprites.</summary>
        /// <param name="img">Image to be slip.</param>
        /// <returns>A list of sprites.</returns>
        protected override List<IImage> GetSprites(IImage img)
        {
            int spriteSize = inputTileset.TileSize();
            int height = inputTileset.SizeHeight();
            int width = inputTileset.SizeWidth();
            IImage[] sprites = new IImage[(img.Width / spriteSize) * (img.Height / spriteSize)];

            for (int x = 0, i = 0; x < width; x += spriteSize)
            {
                for (int y = 0; y < height; y += spriteSize, i++)
                {
                    sprites[i] = Crop(img, x, y, spriteSize, spriteSize); 
                }
            }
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
            string name = outputTileset.TilesetName();
            int i = 0;

            if (name == Tileset.MV_A5.Name || name == Tileset.MV_BE.Name)
            {
                TilesetConverterVertical con = new TilesetConverterVertical(inputTileset, mode, ignoreAlpha);
                sprites.Clear();
                sprites = con.GetSpritesInRows(img);
            }
            
            //For each image
            while (i < sprites.Count)
            {
                IImage tempBmp = GetOutputImage(img);

                //Set image format
                if (name == Tileset.MV_A12.Name || name == Tileset.MV_A4.Name || name == Tileset.MV_A3.Name)
                {
                    i = PasteEachSpriteVertical(tempBmp, sprites, 0, 0, tempBmp.Height, tempBmp.Width / 2, i);
                    i = PasteEachSpriteVertical(tempBmp, sprites, 0, tempBmp.Width / 2, tempBmp.Height, tempBmp.Width, i);
                }
                else if (name == Tileset.MV_A5.Name)
                {
                    i = PasteEachSpriteHorizontal(tempBmp, sprites, 0, 0, tempBmp.Height, tempBmp.Width, i);
                }
                else if (name == Tileset.MV_BE.Name)
                {
                    i = PasteEachSpriteHorizontal(tempBmp, sprites, 0, 0, tempBmp.Height, tempBmp.Width, i);
                }
     
                images.Add(tempBmp);
            }
            return images.ToArray();
        }
    }
}
