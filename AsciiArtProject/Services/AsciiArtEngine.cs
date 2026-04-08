using AsciiArtProject.Interfaces;

namespace AsciiArtProject.Services
{
    public class AsciiArtEngine
    {
        private readonly IImageReader _reader;
        private readonly IAsciiConverter _converter;
        private readonly IEnumerable<IOutputProvider> _outputProviders; 

        public AsciiArtEngine(IImageReader reader, IAsciiConverter converter, IEnumerable<IOutputProvider> outputProviders)
        {
            _reader = reader;
            _converter = converter;
            _outputProviders = outputProviders;
        }

        public void Run(string inputPath)
        {
            try
            {
                Console.WriteLine("Починаємо генерацію ASCII art...\n");
                foreach (var provider in _outputProviders)
                {
                    Console.WriteLine($"-> Генеруємо версію шириною {provider.MaxWidth} символів...");
                    var pixels = _reader.LoadImage(inputPath, provider.MaxWidth);
                    string asciiResult = _converter.ConvertToAscii(pixels);
                    provider.Output(asciiResult);
                }
                Console.WriteLine("Всі операції успішно завешено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Сталася помилка: {ex.Message}");
            }
        }
    }
}