namespace AsciiArtProject.Interfaces
{
    /// <summary>
    /// Defines the contract for outputting the generated ASCII art to a specific destination 
    /// (e.g., Console, File System, Network).
    /// </summary>
    public interface IOutputProvider
    {
        /// <summary>
        /// Gets the maximum character width supported by this specific output provider.
        /// Used to prevent line-wrapping artifacts in restricted environments like terminals.
        /// </summary>
        int MaxWidth { get; } 

        /// <summary>
        /// Renders or saves the provided ASCII art string to the target destination.
        /// </summary>
        /// <param name="asciiArt">The fully generated ASCII art string.</param>
        void Output(string asciiArt); 
    }
}