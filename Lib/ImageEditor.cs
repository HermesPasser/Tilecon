using tilecon.Core.Imaging;

namespace tilecon.Core
{
    /// <summary>Image manipulation routines.</summary>
    public class ImageEditor
    {
        /// <summary>Split and save each sprite.</summary>
        /// <param name="img">Image to be cropped in sprites.</param>
        /// <param name="sizeWidth">Sprite width.</param>
        /// <param name="sizeHeight">Sprite heigh.</param>
        /// <returns>Each sprite of the image.</returns>
        public static IImage[] SplitImageInSprites(IImage img, int sizeWidth, int sizeHeight)
        {
            List<IImage> sprites = new List<IImage>();
            for (int y = 0; y < img.Height; y += sizeHeight)
            {
                for (int x = 0; x < img.Width; x += sizeWidth)
                {
                    sprites.Add(Crop(img, x, y, sizeWidth, sizeHeight));
                }
            }

            return sprites.ToArray();
        }

        /// <summary>Split and save each sprite</summary>
        /// <param name="img">Image to be cropped in sprites.</param>
        /// <param name="size">Sprite size.</param>
        /// <returns>Each sprite of the image.</returns>
        public static IImage[] SplitImageInSprites(IImage img, int size)
        {
            return SplitImageInSprites(img, size, size);
        }

        /// <summary>Set a speficy color as transparent.</summary>
        /// <param name="img">Origin image.</param>
        /// <param name="color">Color to be replaced with transparent.</param>
        /// <returns>The image with transparent pixels.</returns>
        public static IImage SetColorAsAlpha(IImage img, Rgba color)
        {
            for (int x = 0; x < img.Width; x++)
                for (int y = 0; y < img.Height; y++)
                    if (img.GetPixel(x, y) == color)
                        img.SetPixel(x, y, Rgba.Transparent);
            return img;
        }

        /// <summary>Checks if two images are equals pixel by pixel.</summary>
        /// <param name="img1">Firs image.</param>
        /// <param name="img2">Second image.</param>
        /// <returns>Return true if the images are equals and false if not.</returns>
        public static bool IsEqual(IImage img1, IImage img2)
        {
            if (img1.Width != img2.Width || img1.Height != img2.Height)
                return false;

            for (int y = 0; y < img1.Height; y++)
            {
                for (int x = 0; x < img1.Width; x++)
                {
                    if (img1.GetPixel(x, y) != img2.GetPixel(x, y))
                        return false;
                }
            }

            return true;
        }

        /// <summary>Crop the image.</summary>
        /// <param name="src">Image to be cropped.</param>
        /// <param name="x">Beginning of the crop in x.</param>
        /// <param name="y">Beginning of the crop in y.</param>
        /// <param name="width">Width of the crop.</param>
        /// <param name="height">Height of the crop.</param>
        /// <returns>Cropped image.</returns>
        public static IImage Crop(IImage src, int x, int y, int width, int height)
        {
            return src.Crop(x, y, width, height);
        }

        /// <summary>Checks if the entire area an image is transparent.</summary>
        /// <param name="img">Image to be checked.</param>
        /// <returns>Return true if is transparent and false if not.</returns>
        public static bool IsAlphaImage(IImage img)
        {
            for (int y = 0; y < img.Height; y++)
            {
                for (int x = 0; x < img.Width; x++)
                {
                    if (img.GetPixel(x, y).A > 0)
                        return false;
                }
            }
            return true;
        }

        /// <summary>Stretch the image.</summary>
        /// <param name="img">Image to be stretched.</param>
        /// <param name="newSize">New size of image.</param>
        /// <returns>Image stretched.</returns>
        public static IImage Stretch(IImage img, int newSize)
        {
            return Stretch(img, newSize, newSize);
        }

        /// <summary>Stretch the image.</summary>
        /// <param name="img">Image to be stretched.</param>
        /// <param name="newSizeX">New size in x of image.</param>
        /// <param name="newSizeY">New size in y of image.</param>
        /// <returns>Image stretched.</returns>
        public static IImage Stretch(IImage img, int newSizeX, int newSizeY)
        {
            return img.Stretch(newSizeX, newSizeY);
        }

        /// <summary>Paste the image into the other.</summary>
        /// <param name="origin">Image where another one will be pasted.</param>
        /// <param name="imgToBePasted">Image to be pasted.</param>
        /// <param name="x">Beginning of the paste in x.</param>
        /// <param name="y">Beginning of the paste in y.</param>
        /// <param name="width">Width of the paste.</param>
        /// <param name="height">Height of the paste.</param>
        /// <returns>The changed image.</returns>
        public static IImage Paste(IImage origin, IImage imgToBePasted, int x, int y, int width, int height)
        {
            origin.Paste(imgToBePasted, x, y, width, height);
            return origin;
        }

        /// <summary>Paste an image in the other where the image is transparent.</summary>
        /// <param name="origin">Image where another one will be pasted.</param>
        /// <param name="imgToBePasted">Image to be pasted.</param>
        /// <returns>The changed image.</returns>
        public static IImage PasteInAlpha(IImage origin, IImage imgToBePasted)
        {
            for (int x = 0; x < origin.Width; x++)
            {
                for (int y = 0; y < origin.Height; y++)
                {
                    if (origin.GetPixel(x, y).A == 0 && x <= imgToBePasted.Width && y <= imgToBePasted.Height)
                        origin.SetPixel(x, y, imgToBePasted.GetPixel(x, y));
                }
            }
            return origin;
        }
    }
}
