using System.Drawing;
using AsciiArtProject.Interfaces;
using AsciiArtProject.Models;

public class BitmapImageReader : IImageReader
    {
        private readonly int _maxWidth =300;

        public PixelData[,] LoadImage(string path, int maxWidth) 
        {
            using (Bitmap originalBitmap = new Bitmap(path))
            {
                int newWidth = maxWidth; 
                double ratio = (double)originalBitmap.Height / originalBitmap.Width;
                int newHeight = (int)(newWidth * ratio * 0.5);

                using (Bitmap resizedBitmap = new Bitmap(newWidth, newHeight))
                {
                    using (Graphics g = Graphics.FromImage(resizedBitmap))
                    {
                        g.DrawImage(originalBitmap, 0, 0, newWidth, newHeight);
                    }

                    PixelData[,] pixels = new PixelData[resizedBitmap.Width, resizedBitmap.Height];
                    
                    for (int y = 0; y < resizedBitmap.Height; y++)
                    {
                        for (int x = 0; x < resizedBitmap.Width; x++)
                        {
                            Color color = resizedBitmap.GetPixel(x, y);
                            pixels[x, y] = new PixelData { R = color.R, G = color.G, B = color.B };
                        }
                    }
                    return pixels;
                }
            }
        }
    }