using AsciiArtProject.Models;

namespace AsciiArtProject.Interfaces;

public interface IAsciiConverter
{

    string ConvertToAscii(PixelData[,] pixels);
    
}