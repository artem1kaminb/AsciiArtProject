using AsciiArtProject.Models;

namespace AsciiArtProject.Interfaces;

/// <summary>
/// Defines the contract for converting pixel data into ASCII art.
/// </summary>
public interface IAsciiConverter
{
    /// <summary>
    /// Converts a 2D array of pixel data into a formatted ASCII string.
    /// </summary>
    /// <param name="pixels">A 2D array of <see cref="PixelData"/> representing the image's RGB values.</param>
    /// <returns>A string containing the generated ASCII art, complete with line breaks.</returns>
    string ConvertToAscii(PixelData[,] pixels);
}