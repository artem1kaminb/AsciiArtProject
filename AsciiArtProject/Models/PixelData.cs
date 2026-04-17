namespace AsciiArtProject.Models;

/// <summary>
/// Represents the Red, Green, and Blue color channels of a single pixel.
/// Designed as a lightweight value type (struct) to ensure memory efficiency 
/// and reduce garbage collection overhead when processing large 2D arrays of image data.
/// </summary>
public struct PixelData
{
    /// <summary>
    /// The intensity of the Red color component (typically ranging from 0 to 255).
    /// </summary>
    public int R;

    /// <summary>
    /// The intensity of the Green color component (typically ranging from 0 to 255).
    /// </summary>
    public int G;

    /// <summary>
    /// The intensity of the Blue color component (typically ranging from 0 to 255).
    /// </summary>
    public int B;
}