
using AsciiArtProject.Interfaces;

namespace AsciiArtProject.Services
{
    public class ConsoleOutputProvider : IOutputProvider
    {
        public int MaxWidth => 150; 

        public void Output(string asciiArt)
        {
            Console.WriteLine("\n--- ASCII ART  ---");
            Console.WriteLine(asciiArt);
            Console.WriteLine("----------------------------------------\n");
        }
    }
}