namespace AsciiArtProject.Interfaces;

/// <summary>
/// Defines the contract for acquiring a file path from the user or system.
/// </summary>
public interface IFileSelector
{
    /// <summary>
    /// Prompts the user or system to select a target file.
    /// </summary>
    /// <returns>The absolute path to the selected file, or <c>null</c> if the operation was canceled.</returns>
    string GetFilePath(); 
}