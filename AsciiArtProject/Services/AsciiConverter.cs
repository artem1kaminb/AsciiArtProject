using System.Text;
using AsciiArtProject.Interfaces;
using AsciiArtProject.Models;

public class AsciiConverter : IAsciiConverter
{
    private readonly char[] _asciiChars = { '@', '%', '#', '*', '+', '=', '-', ':', '.', ' ' };

    public string ConvertToAscii(PixelData[,] pixels)
    {
        int width = pixels.GetLength(0);
        int height = pixels.GetLength(1);
        
        StringBuilder asciiArt = new StringBuilder();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                PixelData pixel = pixels[x, y];
                double luminance = (0.299 * pixel.R) + (0.587 * pixel.G) + (0.114 * pixel.B);
                int index = (int)(luminance * (_asciiChars.Length - 1) / 255);
                
                asciiArt.Append(_asciiChars[index]);
            }
            asciiArt.AppendLine(); 
        }

        return asciiArt.ToString();
    }
}