using AsciiArtProject.Models;

namespace AsciiArtProject.Interfaces
{
    /// <summary>
    /// Defines the contract for reading and parsing image files from the file system.
    /// </summary>
    public interface IImageReader
    {
        /// <summary>
        /// Loads an image from the specified path, resizes it to fit the constraints, 
        /// and extracts its pixel data.
        /// </summary>
        /// <param name="path">The absolute or relative path to the source image file.</param>
        /// <param name="maxWidth">The maximum allowed width for the resulting pixel matrix to ensure proper terminal/file formatting.</param>
        /// <returns>A 2D array of <see cref="PixelData"/> representing the resized image.</returns>
        PixelData[,] LoadImage(string path, int maxWidth); 
    }
}