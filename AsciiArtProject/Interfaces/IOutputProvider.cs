namespace AsciiArtProject.Interfaces
{
    public interface IOutputProvider
    {
        int MaxWidth { get; } 
        void Output(string asciiArt); 
    }
}