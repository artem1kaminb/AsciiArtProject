using AsciiArtProject.Interfaces;

namespace AsciiArtProject.Services
{
    public class FileOutputProvider : IOutputProvider
    {
        private readonly string _filePath;

        public int MaxWidth => 300; 

        public FileOutputProvider(string filePath)
        {
            _filePath = filePath;
        }

        public void Output(string asciiArt)
        {
            File.WriteAllText(_filePath, asciiArt);
            Console.WriteLine($"[Збережено у файл : {_filePath}]");
        }
    }
}