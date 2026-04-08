using AsciiArtProject.Models;

namespace AsciiArtProject.Interfaces
{
    public interface IImageReader
    {

        PixelData[,] LoadImage(string path, int maxWidth); 
    }
}